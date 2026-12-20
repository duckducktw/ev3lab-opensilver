using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.Compiler;
using NationalInstruments.LabVIEW.Compiler.Interfaces;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.SemanticAnalysis;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public sealed class CompileTarget : ICompileTarget, IAnalyzerTarget, IDisposable, IPartImportsSatisfiedNotification
{
	private enum ParserState
	{
		NoCharacters,
		NewWord,
		Normal
	}

	private IVivmCompileTargetHelper _compileHelper;

	private string _runtimeArchitechure;

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public ITargetCommunication TargetLink { get; set; }

	public ProjectFileHelper ProjectFileHelper { get; private set; }

	[Import]
	public IProvideProjectDeploymentInfo ProjectDeploymentInfo { get; set; }

	public void OnImportsSatisfied()
	{
		SyncToTargetRuntime();
		ProjectFileHelper = new ProjectFileHelper(DocumentManager);
	}

	private void SyncToTargetRuntime()
	{
		if (!(_runtimeArchitechure == TargetLink.RuntimeType))
		{
			_runtimeArchitechure = TargetLink.RuntimeType;
			switch (_runtimeArchitechure)
			{
			default:
				_compileHelper = new NxtCompileTargetHelper();
				break;
			case "PBR":
				_compileHelper = new PBrickCompileTargetHelper();
				break;
			case "LVM":
			case "VIVM":
				_compileHelper = new AbstractDeviceCompileTargetHelper();
				break;
			}
		}
	}

	public IEnumerable<IDFIRTransform> GetDFIRTransformSchedule(ICompileCache compileCache)
	{
		return _compileHelper.GetDFIRTransformSchedule(compileCache);
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Collections.Generic.List`1<System.String>", Justification = "TODO")]
	public IBuiltPackage Compile(ICompileSpec compileSpec)
	{
		SyncToTargetRuntime();
		X3CompileTargetHelperCommon.MailboxNames = new List<Tuple<string, IDataType>>();
		X3CompileTargetHelperCommon.LoopInterruptNames = new List<string>();
		if (compileSpec is VICompileSpec vICompileSpec)
		{
			Document documentByName = ProjectFileHelper.DocumentManager.GetDocumentByName(vICompileSpec.VIName);
			X3CompileTargetHelperCommon.SourceVI = documentByName.Envoy.Definition as NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument;
			X3CompileTargetHelperCommon.TopLevelVIName = vICompileSpec.DFIRVI.Name;
			List<VICompileSpec> vICompileSpecsForThisAndDependentVIs = vICompileSpec.GetVICompileSpecsForThisAndDependentVIs();
			List<NationalInstruments.LabVIEW.DFIR.VirtualInstrument> dfirVIs = VICompileTargetHelper.GetDFIRForCompileSpecs(vICompileSpecsForThisAndDependentVIs, this);
			List<NationalInstruments.LabVIEW.DFIR.VirtualInstrument> list = new List<NationalInstruments.LabVIEW.DFIR.VirtualInstrument>();
			list.Add(vICompileSpec.DFIRVI);
			List<string> source = FilterDFIRGraph(vICompileSpec.DFIRVI, dfirVIs);
			list.AddRange(source.Select((string s) => dfirVIs.Single((NationalInstruments.LabVIEW.DFIR.VirtualInstrument vi) => vi.Name == s)));
			ModuleBuilder builder = new ModuleBuilder();
			AllocatorVisitor visitor = new AllocatorVisitor(builder);
			foreach (NationalInstruments.LabVIEW.DFIR.VirtualInstrument item in list)
			{
				item.AcceptVisitor(visitor);
			}
			CodeGenVisitor codeGenVisitor = GetCodeGenVisitor(builder);
			foreach (NationalInstruments.LabVIEW.DFIR.VirtualInstrument item2 in list)
			{
				codeGenVisitor.SupportExecutionHighlight = item2.VI.Name == X3CompileTargetHelperCommon.TopLevelVIName && !(_runtimeArchitechure == "NXT");
				item2.AcceptVisitor(codeGenVisitor);
			}
			string deploymentFolderName = ProjectDeploymentInfo.DeploymentFolderName;
			return BuildPackage(builder, list[0].Name, deploymentFolderName);
		}
		return null;
	}

	private List<string> FilterDFIRGraph(NationalInstruments.LabVIEW.DFIR.Structure structure, List<NationalInstruments.LabVIEW.DFIR.VirtualInstrument> fullHierarchy)
	{
		List<string> list = new List<string>();
		foreach (NationalInstruments.LabVIEW.DFIR.Diagram diagram in structure.Diagrams)
		{
			foreach (NationalInstruments.LabVIEW.DFIR.Node node in diagram.Nodes)
			{
				if (node is NationalInstruments.LabVIEW.DFIR.Structure structure2)
				{
					list.AddRange(FilterDFIRGraph(structure2, fullHierarchy));
				}
				NationalInstruments.LabVIEW.DFIR.MethodCall methodCall = node as NationalInstruments.LabVIEW.DFIR.MethodCall;
				if (methodCall != null)
				{
					NationalInstruments.LabVIEW.DFIR.VirtualInstrument virtualInstrument = fullHierarchy.Where((NationalInstruments.LabVIEW.DFIR.VirtualInstrument vi) => vi.Name == methodCall.TargetName.ToString()).FirstOrDefault();
					if (virtualInstrument != null)
					{
						list.Add(methodCall.TargetName.Leaf);
						list.AddRange(FilterDFIRGraph(virtualInstrument, fullHierarchy));
					}
				}
			}
		}
		return list.Distinct().ToList();
	}

	private BuiltPackage BuildPackage(ModuleBuilder builder, string programName, string projectName)
	{
		BuiltPackage builtPackage = _compileHelper.BuildPackage(builder, programName);
		builtPackage.RootPath = _compileHelper.RootPath(Path.GetFileNameWithoutExtension(projectName));
		IEnumerable<string> filenamesInProject = ProjectFileHelper.GetFilenamesInProject();
		foreach (string item in filenamesInProject)
		{
			if (item.EndsWith(".rsf", StringComparison.OrdinalIgnoreCase) || item.EndsWith(".rgf", StringComparison.OrdinalIgnoreCase))
			{
				MemoryStream memoryStream = ProjectFileHelper.ReadFileFromProject(item);
				memoryStream.Position = 0L;
				byte[] array = new byte[memoryStream.Length];
				memoryStream.Read(array, 0, (int)memoryStream.Length);
				builtPackage.AddFile(item, array);
			}
		}
		return builtPackage;
	}

	private CodeGenVisitor GetCodeGenVisitor(ModuleBuilder builder)
	{
		return _compileHelper.GetCodeGenVisitor(builder);
	}

	public static string ConvertToValidCompiledName(string rawName)
	{
		StringBuilder stringBuilder = new StringBuilder(rawName.Length);
		ParserState parserState = ParserState.NoCharacters;
		foreach (char c in rawName)
		{
			if (char.IsLetter(c))
			{
				if (parserState == ParserState.NoCharacters || parserState == ParserState.NewWord)
				{
					stringBuilder.Append(char.ToUpperInvariant(c));
				}
				else
				{
					stringBuilder.Append(c);
				}
				parserState = ParserState.Normal;
			}
			else if (char.IsDigit(c))
			{
				if (parserState == ParserState.NoCharacters)
				{
					stringBuilder.Append('_');
				}
				stringBuilder.Append(c);
				parserState = ParserState.NewWord;
			}
			else if (parserState != ParserState.NoCharacters)
			{
				parserState = ParserState.NewWord;
			}
		}
		if (parserState == ParserState.NoCharacters)
		{
			stringBuilder.Append('_');
		}
		return stringBuilder.ToString();
	}

	string IAnalyzerTarget.ConvertToValidCompiledName(string name)
	{
		return ConvertToValidCompiledName(name);
	}

	void IAnalyzerTarget.TargetCheckNode(NationalInstruments.LabVIEW.DFIR.Node node, InternalTypePropagationVisitor typePropVisitor)
	{
		SparseAttributeToken<bool> orCreateNamedSparseAttributeToken = node.VI.GetOrCreateNamedSparseAttributeToken<bool>("X3UnwiredSequenceIn");
		NationalInstruments.LabVIEW.DFIR.Structure structure = null;
		if (node is LoopIndex loopIndex)
		{
			structure = loopIndex.ParentStructure;
		}
		if (node is NationalInstruments.LabVIEW.DFIR.CaseSelector caseSelector)
		{
			structure = caseSelector.ParentStructure;
		}
		if (structure != null && structure.GetAttribute(orCreateNamedSparseAttributeToken))
		{
			node.SetAttribute(orCreateNamedSparseAttributeToken, value: true);
			foreach (NationalInstruments.LabVIEW.DFIR.Diagram diagram in structure.Diagrams)
			{
				foreach (NationalInstruments.LabVIEW.DFIR.Node node2 in diagram.Nodes)
				{
					node2.SetAttribute(orCreateNamedSparseAttributeToken, value: true);
				}
			}
		}
		if (!node.GetAttribute(orCreateNamedSparseAttributeToken))
		{
			return;
		}
		SemanticUserMessageCollection semanticUserMessages = node.GetSemanticUserMessages(typePropVisitor.CallingSemanticAnalyzer);
		semanticUserMessages.AddMessage(new SemanticUserMessage(NationalInstruments.LabVIEW.SemanticAnalysis.SemanticUserMessageSeverity.Warning, SemanticUserMessageCategory.CompileTarget, 0, "UnwiredSequence"));
		foreach (NationalInstruments.LabVIEW.DFIR.Node orderDownstreamNode in node.OrderDownstreamNodes)
		{
			orderDownstreamNode.SetAttribute(orCreateNamedSparseAttributeToken, value: true);
		}
	}

	public IEnumerable<string> GetReservedPropertyNames()
	{
		return from property in typeof(DataContext).GetProperties()
			select property.Name;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public CopyCompareResult CompareTypesForCopy(IDataType sourceType, IDataType sinkType)
	{
		if (sourceType == BuiltinDataType.Boolean)
		{
			if (sinkType.IsNumeric() || sinkType == BuiltinDataType.String || sinkType == BuiltinDataType.BooleanArray1D)
			{
				return CopyCompareResult.ConversionRequired;
			}
		}
		else if (sourceType.IsNumeric() && (sinkType == BuiltinDataType.String || (sinkType.IsArray && sinkType.GetElementType().IsNumeric())))
		{
			return CopyCompareResult.ConversionRequired;
		}
		return CompareDataTypes.CompareTypesForCopy(sourceType, sinkType);
	}

	public bool IsRecursionSupported()
	{
		return false;
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "isDisposing", Justification = "TODO")]
	private void Dispose(bool isDisposing)
	{
	}

	public static string FormatAllocationIdentifier(string viName, string nodeIdentifier, int index)
	{
		return viName + ":" + nodeIdentifier + ":t" + index;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "w", Justification = "TODO")]
	public static string AllocationIdentifier(NationalInstruments.SourceModel.Modeling.Wire w)
	{
		string result = null;
		NationalInstruments.SourceModel.Modeling.Terminal sourceTerminal = w.SourceTerminal;
		if (sourceTerminal != null && sourceTerminal.Connected)
		{
			NationalInstruments.SourceModel.Modeling.Terminal connectedTerminal = sourceTerminal.ConnectedTerminal;
			if (connectedTerminal.Parent is Connectable connectable)
			{
				result = FormatAllocationIdentifier(w.Model.ToString(), connectable.IdentifierPath, connectedTerminal.Index);
			}
		}
		return result;
	}
}

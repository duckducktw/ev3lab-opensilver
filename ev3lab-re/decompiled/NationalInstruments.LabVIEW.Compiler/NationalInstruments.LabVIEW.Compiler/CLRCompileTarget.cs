using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.Compiler.Interfaces;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.DFIR.Transforms.Compiler;
using NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;
using NationalInstruments.LabVIEW.DFIR.Transforms.Optimization;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.ILBackEndCompiler;
using NationalInstruments.LabVIEW.SemanticAnalysis;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "CLR", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT015:TypeNamesDoNotUseMfcConventions", Justification = "TODO")]
public sealed class CLRCompileTarget : ICompileTarget, IAnalyzerTarget, IDisposable, IXamlGenerator
{
	private enum ParserState
	{
		NoCharacters,
		NewWord,
		Normal
	}

	private XamlPlatformOption _xamlPlatform;

	private static readonly SemanticUserMessage _arrayHasTooManyDims = new SemanticUserMessage(NationalInstruments.LabVIEW.SemanticAnalysis.SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.CompileTarget, 0, "Arrays cannot have more than 32 dimensions in this target.");

	internal bool IsCrossCompiling { get; private set; }

	public ICompositionHost Host { get; private set; }

	public CLRCompileTarget(ICompositionHost host)
		: this(host, crossCompile: false)
	{
	}

	public CLRCompileTarget(ICompositionHost host, bool crossCompile)
	{
		Host = host;
		IsCrossCompiling = crossCompile;
		if (crossCompile)
		{
			_xamlPlatform = XamlPlatformOption.Silverlight;
		}
		else
		{
			_xamlPlatform = XamlPlatformOption.Current;
		}
	}

	public IBuiltPackage Compile(ICompileSpec compileSpec)
	{
		if (compileSpec is VICompileSpec vICompileSpec)
		{
			List<VICompileSpec> vICompileSpecsForThisAndDependentVIs = vICompileSpec.GetVICompileSpecsForThisAndDependentVIs();
			string vINamespace = vICompileSpec.VINamespace;
			List<VirtualInstrument> dFIRForCompileSpecs = VICompileTargetHelper.GetDFIRForCompileSpecs(vICompileSpecsForThisAndDependentVIs, this);
			List<string> list = new List<string>(vICompileSpecsForThisAndDependentVIs.Count);
			foreach (VICompileSpec item in vICompileSpecsForThisAndDependentVIs)
			{
				list.Add(item.GetXaml(_xamlPlatform));
			}
			GenerateDebugAssembly(vINamespace, dFIRForCompileSpecs, list);
			using AssemblyGenerator assemblyGenerator = GetAssemblyGenerator(new AssemblyName(vINamespace));
			assemblyGenerator.Compile(dFIRForCompileSpecs, list);
			string vIName = vICompileSpec.VIName;
			return new CLRBuiltPackage(assemblyGenerator.AssemblyBuilder, vINamespace + ".MyClass", vIName);
		}
		throw new NotImplementedException("Unknown compile spec.");
	}

	private AssemblyGenerator GetAssemblyGenerator(AssemblyName assemblyName)
	{
		return new MemoryAssemblyGenerator(assemblyName, this);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "viPanels", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "baseAssemblyName", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "dfirVIs", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void GenerateDebugAssembly(string baseAssemblyName, IList<VirtualInstrument> dfirVIs, IList<string> viPanels)
	{
	}

	public IEnumerable<IDFIRTransform> GetDFIRTransformSchedule(ICompileCache compileCache)
	{
		yield return new PluginNodeDecomposition();
		yield return new PolymorphicDecomposition();
		yield return new ForLoopWireNTransform();
		yield return new ForLoopHandleZeroNTransform();
		yield return new LoopInvariantCodeMotion();
		ClumperTransform clumperTransform = new ClumperTransform(new SetNodeClumpStartVisitor());
		GlobberTransform globberTransform = new GlobberTransform(new CLRAssignClumpsToGlobs())
		{
			ClumperTransform = clumperTransform
		};
		yield return clumperTransform;
		yield return globberTransform;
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

	public IEnumerable<string> GetReservedPropertyNames()
	{
		return from property in typeof(DataContext).GetProperties()
			select property.Name;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public CopyCompareResult CompareTypesForCopy(IDataType sourceType, IDataType sinkType)
	{
		return CompareDataTypes.CompareTypesForCopy(sourceType, sinkType);
	}

	public void TargetCheckNode(NationalInstruments.LabVIEW.DFIR.Node node, InternalTypePropagationVisitor typePropagationVisitor)
	{
		if (node is NationalInstruments.LabVIEW.DFIR.Structure || node is NationalInstruments.LabVIEW.DFIR.Diagram)
		{
			return;
		}
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal in node.Terminals)
		{
			IDataType dataType = terminal.DataType;
			if (dataType.IsArray && dataType.GetArrayRank() > 32)
			{
				SemanticUserMessageCollection semanticUserMessages = node.GetSemanticUserMessages(typePropagationVisitor.CallingSemanticAnalyzer);
				semanticUserMessages.AddMessage(_arrayHasTooManyDims);
				break;
			}
		}
	}

	public bool IsRecursionSupported()
	{
		return true;
	}

	string IXamlGenerator.Generate(object value, Type type)
	{
		if (type.IsSubclassOf(typeof(DependencyObject)) || type.IsValueType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Indent = true;
			xmlWriterSettings.IndentChars = "    ";
			xmlWriterSettings.OmitXmlDeclaration = true;
			xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
			XmlWriterSettings settings = xmlWriterSettings;
			using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, settings))
			{
				XamlModelGenerator exportedValue = Host.GetExportedValue<XamlModelGenerator>();
				exportedValue.Initialize(xmlWriter, XamlGeneratorOption.CompileTime, PropertyContext.EmptyContext);
				exportedValue.WriteObject(value);
				xmlWriter.Flush();
			}
			return stringBuilder.ToString();
		}
		return null;
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "isDisposing", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void Dispose(bool isDisposing)
	{
	}
}

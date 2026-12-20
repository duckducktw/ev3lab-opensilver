using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.ILBackEndCompiler;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;
using NationalInstruments.LabVIEW.Math;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "CLR", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT015:TypeNamesDoNotUseMfcConventions", Justification = "TODO")]
[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public class CLRModelBuilder : NodeVisitor
{
	private AttributeToken<Clump> _clumpToken;

	private NationalInstruments.LabVIEW.DFIR.Diagram _currentDiagram;

	private static readonly string[] _predefinedNames = (from m in typeof(object).GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
		select m.Name).ToArray();

	private string PanelXaml { get; set; }

	private Dictionary<NationalInstruments.LabVIEW.DFIR.Node, Element> DFIRNodeToILNodeMap { get; set; }

	private Dictionary<NationalInstruments.LabVIEW.DFIR.Terminal, NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Terminal> DFIRTerminalToILTerminalMap { get; set; }

	private Dictionary<Glob, NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Glob> DFIRGlobToILGlobMap { get; set; }

	public NationalInstruments.LabVIEW.ILBackEndCompiler.Model.VirtualInstrument CurrentVI { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<CompiledMethodInfo> MethodsNeedingCompile { get; private set; }

	public Namespace Namespace { get; private set; }

	private Class Class { get; set; }

	private Element GetParent(NationalInstruments.LabVIEW.DFIR.Node dfirNode)
	{
		Glob glob = dfirNode.GetAttribute(_clumpToken).Glob;
		if (dfirNode.ParentDiagram.ParentStructure is NationalInstruments.LabVIEW.DFIR.VirtualInstrument)
		{
			return DFIRGlobToILGlobMap[glob];
		}
		Glob glob2 = dfirNode.ParentDiagram.ParentStructure.GetAttribute(_clumpToken).Glob;
		if (glob2 == glob)
		{
			return GetILNode(dfirNode.ParentDiagram);
		}
		return DFIRGlobToILGlobMap[glob];
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "nameSpace", Justification = "TODO")]
	public CLRModelBuilder(Namespace nameSpace, Class className, string panelXaml)
	{
		DFIRNodeToILNodeMap = new Dictionary<NationalInstruments.LabVIEW.DFIR.Node, Element>(64);
		DFIRTerminalToILTerminalMap = new Dictionary<NationalInstruments.LabVIEW.DFIR.Terminal, NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Terminal>(128);
		MethodsNeedingCompile = new List<CompiledMethodInfo>();
		DFIRGlobToILGlobMap = new Dictionary<Glob, NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Glob>();
		Namespace = nameSpace;
		Class = className;
		PanelXaml = panelXaml;
	}

	public void BuildModel(NationalInstruments.LabVIEW.DFIR.VirtualInstrument virtualInstrument)
	{
		CreateVI(virtualInstrument);
		SparseAttributeToken<List<Glob>> namedSparseAttributeToken = virtualInstrument.GetNamedSparseAttributeToken<List<Glob>>("Globber:ListOfGlobs");
		List<Glob> attribute = virtualInstrument.GetAttribute(namedSparseAttributeToken);
		foreach (Glob item in attribute)
		{
			DFIRGlobToILGlobMap.Add(item, CurrentVI.AddGlob());
		}
		MapNode(virtualInstrument.BlockDiagram, CurrentVI.MainGlob);
		virtualInstrument.AcceptVisitor(this);
		_clumpToken = virtualInstrument.GetNamedAttributeToken<Clump>("Clumper:Clump");
		SparseAttributeToken<List<Clump>> namedSparseAttributeToken2 = virtualInstrument.GetNamedSparseAttributeToken<List<Clump>>("Clumper:DiagramClumps");
		List<Clump> attribute2 = virtualInstrument.GetAttribute(namedSparseAttributeToken2);
		foreach (Clump item2 in attribute2)
		{
			_currentDiagram = (NationalInstruments.LabVIEW.DFIR.Diagram)item2.Nodes[0];
			foreach (NationalInstruments.LabVIEW.DFIR.Node item3 in item2.Nodes.TakeWhile((NationalInstruments.LabVIEW.DFIR.Node n) => !(n is NationalInstruments.LabVIEW.DFIR.ClumpStart)))
			{
				item3.AcceptVisitor(this);
			}
			foreach (Clump item4 in item2.ClumpsOfDiagram.Skip(1))
			{
				foreach (NationalInstruments.LabVIEW.DFIR.Node node in item4.Nodes)
				{
					node.AcceptVisitor(this);
				}
			}
			foreach (NationalInstruments.LabVIEW.DFIR.Node item5 in item2.Nodes.SkipWhile((NationalInstruments.LabVIEW.DFIR.Node n) => !(n is NationalInstruments.LabVIEW.DFIR.ClumpStart)))
			{
				item5.AcceptVisitor(this);
			}
		}
		ConnectNodes();
	}

	private void CreateVI(NationalInstruments.LabVIEW.DFIR.VirtualInstrument virtualInstrument)
	{
		List<Attribute> list = new List<Attribute>();
		string text = virtualInstrument.Name;
		if (text.EndsWith(".vix", StringComparison.Ordinal))
		{
			text = text.Substring(0, text.Length - 4);
		}
		text = CLRCompileTarget.ConvertToValidCompiledName(text);
		List<string> list2 = _predefinedNames.ToList();
		foreach (Element child in Class.Children)
		{
			list2.Add(child.Name);
		}
		string text2 = text;
		int num = 2;
		while (list2.Contains(text2))
		{
			text2 = text + num.ToString(CultureInfo.InvariantCulture);
			num++;
		}
		if (virtualInstrument.IsReentrant)
		{
			list.Add(new ReentrantAttribute());
		}
		CurrentVI = new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.VirtualInstrument(Class, virtualInstrument.Name, text2, Visibility.Public, list, PanelXaml);
	}

	protected override void VisitNode(NationalInstruments.LabVIEW.DFIR.Node node)
	{
		throw new NotImplementedException();
	}

	protected override void VisitBorderNode(NationalInstruments.LabVIEW.DFIR.BorderNode borderNode)
	{
		VisitNode(borderNode);
	}

	protected override void VisitCaseSelector(CaseSelector caseSelector)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.CaseStructure caseStructure = GetILNode(caseSelector.ParentStructure) as NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.CaseStructure;
		caseStructure.VerifyArgumentIsNotNull("parent");
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Tunnel clrNode = caseStructure.CreateCaseSelector();
		MapBorderNodeAndTerminals(caseSelector, clrNode);
		if (caseSelector.DefaultDiagramIndex >= 0)
		{
			caseStructure.SetDefaultCase(caseSelector.DefaultDiagramIndex);
		}
		foreach (CaseSelectorRange range in caseSelector.Ranges)
		{
			caseStructure.AddRange(range.Range, range.DiagramIndex);
		}
	}

	protected override void VisitCaseStructure(NationalInstruments.LabVIEW.DFIR.CaseStructure caseStructure)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.CaseStructure clrNode = new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.CaseStructure(GetParent(caseStructure), caseStructure.UniqueId);
		MapNode(caseStructure, clrNode);
		VisitStructure(caseStructure);
	}

	protected override void VisitClumpEnd(NationalInstruments.LabVIEW.DFIR.ClumpEnd clumpEnd)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.ClumpEnd clumpEnd2 = new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.ClumpEnd(GetParent(clumpEnd), clumpEnd.ClumpId);
		MapNode(clumpEnd, clumpEnd2);
		Element iLNode = GetILNode(_currentDiagram);
		if (iLNode is NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Diagram diagram)
		{
			diagram.AddClumpEndToResetList(clumpEnd2);
			return;
		}
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Glob glob = iLNode as NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Glob;
		glob.AddClumpEndToResetList(clumpEnd2);
	}

	protected override void VisitClumpStart(NationalInstruments.LabVIEW.DFIR.ClumpStart clumpStart)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.ClumpStart clrNode = new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.ClumpStart(GetParent(clumpStart), clumpStart.ClumpId);
		MapNode(clumpStart, clrNode);
	}

	protected override void VisitConstant(NationalInstruments.LabVIEW.DFIR.Constant constant)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Constant clrNode = new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Constant(GetParent(constant), constant.UniqueId, constant.OutputTerminal.DataType, constant.Value);
		MapNodeAndTerminals(constant, clrNode);
	}

	protected override void VisitDataAccessor(NationalInstruments.LabVIEW.DFIR.DataAccessor dataAccessor)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Node node = null;
		if (0 == 0)
		{
			NationalInstruments.LabVIEW.ILBackEndCompiler.Model.DataItem dataItem = CurrentVI.DataItems.First((NationalInstruments.LabVIEW.ILBackEndCompiler.Model.DataItem accessor) => accessor.Name == dataAccessor.DataItem.CompiledName);
			node = dataItem.CreateDataAccessor(GetParent(dataAccessor), dataAccessor.UniqueId);
		}
		MapNodeAndTerminals(dataAccessor, node);
	}

	protected override void VisitDiagram(NationalInstruments.LabVIEW.DFIR.Diagram diagram)
	{
	}

	protected override void VisitForLoop(ForLoop forLoop)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Loop clrNode = new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Loop(GetParent(forLoop), forLoop.UniqueId, "ForLoop");
		MapNode(forLoop, clrNode);
		VisitLoop(forLoop);
	}

	protected override void VisitFrame(NationalInstruments.LabVIEW.DFIR.Frame frame)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Frame clrNode = new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Frame(GetParent(frame), frame.UniqueId);
		MapNode(frame, clrNode);
		VisitStructure(frame);
	}

	protected override void VisitLoop(NationalInstruments.LabVIEW.DFIR.Loop loop)
	{
		VisitStructure(loop);
	}

	protected override void VisitLoopCondition(NationalInstruments.LabVIEW.DFIR.LoopCondition loopCondition)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Loop loop = GetILNode(loopCondition.ParentStructure) as NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Loop;
		loop.VerifyArgumentIsNotNull("loop");
		loop.CreateCondition(loopCondition.UniqueId, loopCondition.Condition == LoopConditionType.StopIfTrue);
		MapNodeAndTerminals(loopCondition, loop.Condition);
	}

	protected override void VisitLoopIndex(LoopIndex loopIndex)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Loop loop = GetILNode(loopIndex.ParentStructure) as NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Loop;
		loop.VerifyArgumentIsNotNull("loop");
		loop.CreateIteration(loopIndex.UniqueId);
		MapNodeAndTerminals(loopIndex, loop.Iteration);
	}

	protected override void VisitLoopMax(LoopMax loopMax)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Loop loop = GetILNode(loopMax.ParentStructure) as NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Loop;
		loop.VerifyArgumentIsNotNull("loop");
		loop.CreateCount(loopMax.UniqueId, loopMax.GetOuterTerminal(0).IsConnected);
		MapBorderNodeAndTerminals(loopMax, loop.Count);
	}

	protected override void VisitMethodCall(NationalInstruments.LabVIEW.DFIR.MethodCall methodCall)
	{
		IMethodBase methodBase = methodCall.Overloads[methodCall.ResolvedOverload];
		IMethodInfo methodInfo = methodBase as IMethodInfo;
		if (!methodBase.IsCompiled && methodInfo != null)
		{
			CompiledMethodInfo compiledMethodInfo = new CompiledMethodInfo(methodInfo);
			MethodsNeedingCompile.Add(compiledMethodInfo);
			methodBase = compiledMethodInfo;
		}
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Node node = null;
		node = ((!methodBase.IsConstructor) ? ((NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Node)new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(GetParent(methodCall), methodCall.UniqueId, methodBase as IMethodInfo)) : ((NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Node)new ConstructorCall(GetParent(methodCall), methodCall.UniqueId, methodBase as IConstructorInfo)));
		MapNode(methodCall, node);
		int num = 0;
		if (!methodBase.IsStatic)
		{
			if (methodBase.IsConstructor)
			{
				num++;
			}
			else
			{
				NationalInstruments.LabVIEW.DFIR.Terminal terminal = methodCall.Terminals[num];
				NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Terminal terminal2 = null;
				terminal2 = node.CreateInputTerminal(terminal.DataType, createOutputWire: true);
				DFIRTerminalToILTerminalMap.Add(terminal, terminal2);
				num++;
				NationalInstruments.LabVIEW.DFIR.Terminal key = methodCall.Terminals[num];
				DFIRTerminalToILTerminalMap.Add(key, terminal2);
				num++;
			}
		}
		IParameterInfo[] parameters = methodBase.GetParameters();
		foreach (IParameterInfo parameter in parameters)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal terminal3 = methodCall.Terminals[num];
			NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Terminal terminal4 = null;
			if (terminal3.Direction == Direction.Input)
			{
				bool flag = NationalInstruments.LabVIEW.DFIR.MethodCall.ParameterNeedsTwoTerminals(parameter);
				terminal4 = node.CreateInputTerminal(terminal3.DataType, flag);
				if (flag)
				{
					num++;
					NationalInstruments.LabVIEW.DFIR.Terminal key2 = methodCall.Terminals[num];
					DFIRTerminalToILTerminalMap.Add(key2, terminal4);
				}
			}
			else
			{
				if (terminal3.Direction != Direction.Output)
				{
					throw new LogicException("Don't know what to do with a terminal of direction " + terminal3.Direction);
				}
				terminal4 = node.CreateOutputTerminal(terminal3.DataType);
			}
			DFIRTerminalToILTerminalMap.Add(terminal3, terminal4);
			num++;
		}
		if (num < methodCall.Terminals.Count || methodBase.IsConstructor)
		{
			NationalInstruments.LabVIEW.DFIR.Terminal terminal5 = null;
			terminal5 = ((!methodBase.IsConstructor) ? methodCall.Terminals[num] : methodCall.Terminals[0]);
			NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Terminal value = node.CreateReturnTerminal(terminal5.DataType);
			DFIRTerminalToILTerminalMap.Add(terminal5, value);
		}
	}

	protected override void VisitPrimitive(NationalInstruments.LabVIEW.DFIR.Primitive primitive)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Node node = CreatePrimitiveOnDiagram(primitive, GetParent(primitive));
		LogicException.Assert(node != null, "Failed to create primitive for " + primitive.ResourceId);
		MapNodeAndTerminals(primitive, node);
	}

	protected override void VisitArrayIndexNode(ArrayIndexNode arrayIndexNode)
	{
		ArrayIndex clrNode = new ArrayIndex(GetParent(arrayIndexNode), arrayIndexNode.UniqueId, arrayIndexNode.NumberOfChunks);
		MapGrowableNodeAndTerminals(arrayIndexNode, clrNode);
	}

	protected override void VisitArraySubsetNode(ArraySubsetNode arraySubsetNode)
	{
		ArraySubset clrNode = new ArraySubset(GetParent(arraySubsetNode), arraySubsetNode.UniqueId);
		MapGrowableNodeAndTerminals(arraySubsetNode, clrNode);
	}

	protected override void VisitBuildArrayNode(BuildArrayNode buildArrayNode)
	{
		BuildArray clrNode = new BuildArray(GetParent(buildArrayNode), buildArrayNode.UniqueId);
		MapGrowableNodeAndTerminals(buildArrayNode, clrNode);
	}

	protected override void VisitDecimate1DArrayNode(Decimate1DArrayNode decimateArrayNode)
	{
		DecimateArray clrNode = new DecimateArray(GetParent(decimateArrayNode), decimateArrayNode.UniqueId);
		MapGrowableNodeAndTerminals(decimateArrayNode, clrNode);
	}

	protected override void VisitDeleteFromArrayNode(DeleteFromArrayNode deleteFromArrayNode)
	{
		DeleteFromArray clrNode = new DeleteFromArray(GetParent(deleteFromArrayNode), deleteFromArrayNode.UniqueId);
		MapGrowableNodeAndTerminals(deleteFromArrayNode, clrNode);
	}

	protected override void VisitInitializeArrayNode(InitializeArrayNode initializeArrayNode)
	{
		InitializeArray clrNode = new InitializeArray(GetParent(initializeArrayNode), initializeArrayNode.UniqueId);
		MapGrowableNodeAndTerminals(initializeArrayNode, clrNode);
	}

	protected override void VisitInsertIntoArrayNode(InsertIntoArrayNode insertIntoArrayNode)
	{
		InsertIntoArray clrNode = new InsertIntoArray(GetParent(insertIntoArrayNode), insertIntoArrayNode.UniqueId);
		MapGrowableNodeAndTerminals(insertIntoArrayNode, clrNode);
	}

	protected override void VisitInterleaveArrayNode(InterleaveArrayNode interleaveArrayNode)
	{
		InterleaveArray clrNode = new InterleaveArray(GetParent(interleaveArrayNode), interleaveArrayNode.UniqueId);
		MapGrowableNodeAndTerminals(interleaveArrayNode, clrNode);
	}

	protected override void VisitReplaceArraySubsetNode(ReplaceArraySubsetNode replaceArraySubsetNode)
	{
		ReplaceArraySubset clrNode = new ReplaceArraySubset(GetParent(replaceArraySubsetNode), replaceArraySubsetNode.UniqueId, replaceArraySubsetNode.NumberOfChunks);
		MapGrowableNodeAndTerminals(replaceArraySubsetNode, clrNode);
	}

	protected override void VisitReshapeArrayNode(ReshapeArrayNode reshapeArrayNode)
	{
		ReshapeArray clrNode = new ReshapeArray(GetParent(reshapeArrayNode), reshapeArrayNode.UniqueId);
		MapGrowableNodeAndTerminals(reshapeArrayNode, clrNode);
	}

	protected override void VisitConcatenateNode(ConcatenateNode concatenateNode)
	{
		ConcatenateStrings clrNode = new ConcatenateStrings(GetParent(concatenateNode), concatenateNode.UniqueId);
		MapGrowableNodeAndTerminals(concatenateNode, clrNode);
	}

	protected override void VisitFormatIntoStringNode(FormatIntoStringNode formatIntoStringNode)
	{
		FormatIntoString clrNode = new FormatIntoString(GetParent(formatIntoStringNode), formatIntoStringNode.UniqueId);
		MapGrowableNodeAndTerminals(formatIntoStringNode, clrNode);
	}

	protected override void VisitScanFromStringNode(ScanFromStringNode scanFromStringNode)
	{
		ScanFromString clrNode = new ScanFromString(GetParent(scanFromStringNode), scanFromStringNode.UniqueId);
		MapGrowableNodeAndTerminals(scanFromStringNode, clrNode);
	}

	protected override void VisitStructure(NationalInstruments.LabVIEW.DFIR.Structure structure)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Structure structure2 = GetILNode(structure) as NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Structure;
		structure2.VerifyArgumentIsNotNull("parent");
		int num = 0;
		foreach (NationalInstruments.LabVIEW.DFIR.Diagram diagram in structure.Diagrams)
		{
			if (num >= structure2.Diagrams.Count)
			{
				structure2.AddDiagram();
			}
			NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Diagram clrNode = structure2.Diagrams[num];
			MapNode(diagram, clrNode);
			num++;
		}
		foreach (NationalInstruments.LabVIEW.DFIR.BorderNode borderNode in structure.BorderNodes)
		{
			borderNode.AcceptVisitor(this);
		}
	}

	protected override void VisitTunnel(NationalInstruments.LabVIEW.DFIR.Tunnel tunnel)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Structure structure = GetILNode(tunnel.ParentStructure) as NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Structure;
		structure.VerifyArgumentIsNotNull("parent");
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Tunnel clrNode = new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Tunnel(structure, tunnel.UniqueId, TranslateDirection(tunnel.Direction), tunnel.IsAutoIndexed);
		MapBorderNodeAndTerminals(tunnel, clrNode);
	}

	protected override void VisitLeftShiftRegister(NationalInstruments.LabVIEW.DFIR.LeftShiftRegister leftShiftRegister)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Structure structure = GetILNode(leftShiftRegister.ParentStructure) as NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Structure;
		structure.VerifyArgumentIsNotNull("parent");
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.LeftShiftRegister clrNode = new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.LeftShiftRegister(structure, leftShiftRegister.UniqueId, leftShiftRegister.HistoryDepth, leftShiftRegister.IsInitialized);
		MapNode(leftShiftRegister, clrNode);
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal in leftShiftRegister.Terminals)
		{
			CreateAndMapTerminal(terminal, clrNode);
		}
	}

	protected override void VisitRightShiftRegister(NationalInstruments.LabVIEW.DFIR.RightShiftRegister rightShiftRegister)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Structure structure = GetILNode(rightShiftRegister.ParentStructure) as NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Structure;
		structure.VerifyArgumentIsNotNull("parent");
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.RightShiftRegister rightShiftRegister2 = new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.RightShiftRegister(structure, rightShiftRegister.UniqueId);
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.LeftShiftRegister leftShiftRegister = (NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.LeftShiftRegister)GetILNode(rightShiftRegister.AssociatedLeftShiftRegister);
		leftShiftRegister.VerifyArgumentIsNotNull("clrLeftShiftRegister");
		rightShiftRegister2.AssociateLeftShiftRegister(leftShiftRegister);
		MapBorderNodeAndTerminals(rightShiftRegister, rightShiftRegister2);
	}

	private static BorderNodeDirection TranslateDirection(Direction direction)
	{
		return direction switch
		{
			Direction.Input => BorderNodeDirection.Input, 
			Direction.Output => BorderNodeDirection.Output, 
			_ => throw new ArgumentException("Invalid direction: " + direction), 
		};
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.Labview.ILBackEndCompiler.Model.ParameterDataItem", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.LabVIEW.ILBackEndCompiler.Model.DataItem", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.LabVIEW.ILBackEndCompiler.Model.ParameterDataItem", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.Labview.ILBackEndCompiler.Model.DataItem", Justification = "TODO")]
	protected override void VisitVirtualInstrument(NationalInstruments.LabVIEW.DFIR.VirtualInstrument virtualInstrument)
	{
		foreach (NationalInstruments.LabVIEW.DFIR.DataItem dataItem in virtualInstrument.DataItems)
		{
			if (dataItem.ConnectorPaneConfiguration != DataItemConnectorPaneConfiguration.None)
			{
				bool isPassByReference = dataItem.ConnectorPaneConfiguration == DataItemConnectorPaneConfiguration.Output || dataItem.ConnectorPaneConfiguration == DataItemConnectorPaneConfiguration.InputOutput;
				new ParameterDataItem(CurrentVI, dataItem.Name, dataItem.CompiledName, dataItem.DataType, dataItem.DefaultValue, dataItem.BufferSize, dataItem.IsLatched, isPassByReference, dataItem.ConnectorPaneConfiguration == DataItemConnectorPaneConfiguration.Output);
			}
			else
			{
				new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.DataItem(CurrentVI, dataItem.CompiledName, dataItem.DataType, dataItem.DefaultValue, dataItem.BufferSize, dataItem.IsLatched);
			}
		}
	}

	protected override void VisitWhileLoop(WhileLoop whileLoop)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Loop clrNode = new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Loop(GetParent(whileLoop), whileLoop.UniqueId, "WhileLoop");
		MapNode(whileLoop, clrNode);
		VisitLoop(whileLoop);
	}

	protected override void VisitWire(Wire wire)
	{
	}

	internal Element GetILNode(NationalInstruments.LabVIEW.DFIR.Node dfirNode)
	{
		return DFIRNodeToILNodeMap[dfirNode];
	}

	internal NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Terminal GetILTerminal(NationalInstruments.LabVIEW.DFIR.Terminal dfirTerminal)
	{
		return DFIRTerminalToILTerminalMap[dfirTerminal];
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ClumpStarts", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ClumpEnd", Justification = "TODO")]
	private void ConnectNodes()
	{
		foreach (NationalInstruments.LabVIEW.DFIR.Node key in DFIRNodeToILNodeMap.Keys)
		{
			if (key is NationalInstruments.LabVIEW.DFIR.ClumpEnd)
			{
				NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.ClumpEnd clumpEnd = GetILNode(key) as NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.ClumpEnd;
				foreach (NationalInstruments.LabVIEW.DFIR.Node orderDownstreamNode in key.OrderDownstreamNodes)
				{
					NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.ClumpStart clumpStart = GetILNode(orderDownstreamNode) as NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.ClumpStart;
					LogicException.Assert(clumpStart != null, "ClumpEnd should only have ClumpStarts downstream");
					clumpEnd.ConnectClumpStartAndEnd(clumpStart);
				}
			}
			else if (!(key is Wire) && !(key is NationalInstruments.LabVIEW.DFIR.Structure) && !(key is NationalInstruments.LabVIEW.DFIR.ClumpStart))
			{
				ConnectNode(key);
			}
		}
	}

	private void ConnectNode(NationalInstruments.LabVIEW.DFIR.Node dfirNode)
	{
		if (!(GetILNode(dfirNode) is NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Node))
		{
			return;
		}
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal in dfirNode.Terminals)
		{
			if (terminal.Direction == Direction.Input)
			{
				if (terminal.IsConnected)
				{
					NationalInstruments.LabVIEW.DFIR.Node parentNode = terminal.ConnectedTerminal.ParentNode;
					NationalInstruments.LabVIEW.DFIR.Terminal connectedTerminal = parentNode.Terminals.First((NationalInstruments.LabVIEW.DFIR.Terminal wireTerminal) => wireTerminal.Direction == Direction.Input).ConnectedTerminal;
					NationalInstruments.LabVIEW.DFIR.Node parentNode2 = connectedTerminal.ParentNode;
					GetILNode(parentNode2);
					NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Terminal iLTerminal = GetILTerminal(connectedTerminal);
					NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Terminal iLTerminal2 = GetILTerminal(terminal);
					iLTerminal2.ConnectTerminalAsInput(iLTerminal);
				}
			}
			else if (terminal.Direction != Direction.Output)
			{
				throw new LogicException("Don't know what to do with a terminal of direction " + terminal.Direction);
			}
		}
	}

	private void MapNode(NationalInstruments.LabVIEW.DFIR.Node dfirNode, Element clrNode)
	{
		DFIRNodeToILNodeMap.Add(dfirNode, clrNode);
	}

	private void MapNodeAndTerminals(NationalInstruments.LabVIEW.DFIR.Node dfirNode, NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Node clrNode)
	{
		MapNode(dfirNode, clrNode);
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal item in dfirNode.Terminals.Reverse())
		{
			CreateAndMapTerminal(item, clrNode);
		}
	}

	private void MapBorderNodeAndTerminals(NationalInstruments.LabVIEW.DFIR.BorderNode dfirNode, NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.BorderNode clrNode)
	{
		MapNode(dfirNode, clrNode);
		for (int i = 0; i < dfirNode.GetNumberOfOuterTerminals(); i++)
		{
			CreateAndMapTerminal(dfirNode.GetOuterTerminal(i), clrNode);
		}
		for (int j = 0; j < dfirNode.ParentStructure.Diagrams.Count; j++)
		{
			for (int k = 0; k < dfirNode.GetNumberOfInnerTerminalsPerDiagram(); k++)
			{
				CreateAndMapTerminal(dfirNode.GetInnerTerminal(j, k), clrNode);
			}
		}
	}

	private void MapGrowableNodeAndTerminals(NationalInstruments.LabVIEW.DFIR.Node dfirNode, NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Node clrNode)
	{
		MapNode(dfirNode, clrNode);
		foreach (NationalInstruments.LabVIEW.DFIR.Terminal terminal in dfirNode.Terminals)
		{
			CreateAndMapTerminal(terminal, clrNode);
		}
	}

	private void CreateAndMapTerminal(NationalInstruments.LabVIEW.DFIR.Terminal dfirTerminal, NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Node clrNode)
	{
		NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Terminal terminal = null;
		if (dfirTerminal.Direction == Direction.Input)
		{
			terminal = clrNode.CreateInputTerminal(dfirTerminal.DataType);
		}
		else
		{
			if (dfirTerminal.Direction != Direction.Output)
			{
				throw new LogicException("Don't know what to do with a terminal of direction " + dfirTerminal.Direction);
			}
			terminal = ((!clrNode.UsesReturnTerminal || clrNode.ReturnTerminal != null) ? clrNode.CreateOutputTerminal(dfirTerminal.DataType) : clrNode.CreateReturnTerminal(dfirTerminal.DataType));
		}
		DFIRTerminalToILTerminalMap.Add(dfirTerminal, terminal);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode", Justification = "TODO")]
	internal static NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Node CreatePrimitiveOnDiagram(NationalInstruments.LabVIEW.DFIR.Primitive primitive, Element parent)
	{
		switch (primitive.ResourceId)
		{
		case 1049:
			return new Sign(parent, primitive.UniqueId);
		case 1050:
			return new Add(parent, primitive.UniqueId);
		case 1051:
			return new Subtract(parent, primitive.UniqueId);
		case 1052:
			return new Multiply(parent, primitive.UniqueId);
		case 1053:
			return new Divide(parent, primitive.UniqueId);
		case 1054:
			return new AbsoluteValue(parent, primitive.UniqueId);
		case 1055:
			return new RoundToNearest(parent, primitive.UniqueId);
		case 1056:
			return new QuotientAndRemainder(parent, primitive.UniqueId);
		case 1057:
			return new Increment(parent, primitive.UniqueId);
		case 1058:
			return new Decrement(parent, primitive.UniqueId);
		case 1059:
			return new Reciprocal(parent, primitive.UniqueId);
		case 1060:
			return new SquareRoot(parent, primitive.UniqueId);
		case 1061:
			return new And(parent, primitive.UniqueId);
		case 1062:
			return new Or(parent, primitive.UniqueId);
		case 1063:
			return new ExclusiveOr(parent, primitive.UniqueId);
		case 1064:
			return new Not(parent, primitive.UniqueId);
		case 1069:
			return new Negate(parent, primitive.UniqueId);
		case 1070:
		{
			IMethodInfo methodInfo28 = BuiltinMethodInfo.FromMethodInfo(typeof(RandomVi).GetMethod("Invoke"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo28);
		}
		case 1071:
			return new NotAnd(parent, primitive.UniqueId);
		case 1072:
			return new NotOr(parent, primitive.UniqueId);
		case 1073:
			return new NotExclusiveOr(parent, primitive.UniqueId);
		case 1074:
			return new ScaleByPowerOf2(parent, primitive.UniqueId);
		case 1075:
			return new RoundTowardMinusInfinity(parent, primitive.UniqueId);
		case 1076:
			return new RoundTowardPlusInfinity(parent, primitive.UniqueId);
		case 1080:
			return new Implies(parent, primitive.UniqueId);
		case 1081:
			return new LogicalShift(parent, primitive.UniqueId);
		case 1082:
			return new Rotate(parent, primitive.UniqueId);
		case 1102:
			return new IsEqual(parent, primitive.UniqueId);
		case 1103:
			return new IsGreaterOrEqual(parent, primitive.UniqueId);
		case 1104:
			return new IsLessOrEqual(parent, primitive.UniqueId);
		case 1105:
			return new IsNotEqual(parent, primitive.UniqueId);
		case 1108:
			return new MaxAndMin(parent, primitive.UniqueId, ((MaxAndMinPrimitive)primitive).CompareAggregates);
		case 1110:
			return new IsGreater(parent, primitive.UniqueId);
		case 1111:
			return new IsLess(parent, primitive.UniqueId);
		case 1112:
			return new IsEmptyStringOrPath(parent, primitive.UniqueId);
		case 1113:
			return new IsEqualToZero(parent, primitive.UniqueId);
		case 1114:
			return new IsGreaterOrEqualTo0(parent, primitive.UniqueId);
		case 1115:
			return new IsLessOrEqualTo0(parent, primitive.UniqueId);
		case 1116:
			return new IsNotEqualToZero(parent, primitive.UniqueId);
		case 1117:
			return new IsGreaterThan0(parent, primitive.UniqueId);
		case 1118:
			return new IsLessThan0(parent, primitive.UniqueId);
		case 1119:
			return new IsDecimalDigit(parent, primitive.UniqueId);
		case 1120:
			return new Sort1DArray(parent, primitive.UniqueId);
		case 1123:
			return new IsHexDigit(parent, primitive.UniqueId);
		case 1124:
			return new IsPrintable(parent, primitive.UniqueId);
		case 1125:
			return new IsWhiteSpace(parent, primitive.UniqueId);
		case 1127:
		{
			InRangeAndCoercePrimitive inRangeAndCoercePrimitive = (InRangeAndCoercePrimitive)primitive;
			return new InRangeAndCoerce(parent, primitive.UniqueId, inRangeAndCoercePrimitive.CompareAggregates, inRangeAndCoercePrimitive.IncludeHigh, inRangeAndCoercePrimitive.IncludeLow);
		}
		case 1128:
		{
			IMethodInfo methodInfo27 = BuiltinMethodInfo.FromMethodInfo(typeof(double).GetMethod("IsNaN"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo27);
		}
		case 1129:
			return new IsOctalDigit(parent, primitive.UniqueId);
		case 1140:
		case 1141:
		case 1142:
		case 1143:
		case 1144:
		case 1145:
		case 1146:
		case 1147:
		case 1155:
		case 1156:
			return new NumericConversion(parent, primitive.UniqueId);
		case 1150:
			return new MantissaAndExponent(parent, primitive.UniqueId);
		case 1162:
			return new SwapBytes(parent, primitive.UniqueId);
		case 1163:
			return new SwapWords(parent, primitive.UniqueId);
		case 1167:
			return new NumericConversion(parent, primitive.UniqueId);
		case 1170:
			return new SplitNumber(parent, primitive.UniqueId);
		case 1171:
			return new JoinNumbers(parent, primitive.UniqueId);
		case 1180:
			return new NumberToDecimalString(parent, primitive.UniqueId);
		case 1181:
			return new NumberToHexadecimalString(parent, primitive.UniqueId);
		case 1182:
			return new NumberToOctalString(parent, primitive.UniqueId);
		case 1188:
			return new ToUpperCase(parent, primitive.UniqueId);
		case 1189:
			return new ToLowerCase(parent, primitive.UniqueId);
		case 1200:
		{
			IMethodInfo methodInfo26 = BuiltinMethodInfo.FromMethodInfo(typeof(System.Math).GetMethod("Sin"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo26);
		}
		case 1201:
		{
			IMethodInfo methodInfo25 = BuiltinMethodInfo.FromMethodInfo(typeof(System.Math).GetMethod("Cos"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo25);
		}
		case 1202:
		{
			IMethodInfo methodInfo24 = BuiltinMethodInfo.FromMethodInfo(typeof(System.Math).GetMethod("Tan"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo24);
		}
		case 1203:
		{
			IMethodInfo methodInfo23 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Sec"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo23);
		}
		case 1204:
		{
			IMethodInfo methodInfo22 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Csc"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo22);
		}
		case 1205:
		{
			IMethodInfo methodInfo21 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Cot"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo21);
		}
		case 1206:
		{
			IMethodInfo methodInfo20 = BuiltinMethodInfo.FromMethodInfo(typeof(System.Math).GetMethod("Asin"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo20);
		}
		case 1207:
		{
			IMethodInfo methodInfo19 = BuiltinMethodInfo.FromMethodInfo(typeof(System.Math).GetMethod("Acos"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo19);
		}
		case 1208:
		{
			IMethodInfo methodInfo18 = BuiltinMethodInfo.FromMethodInfo(typeof(System.Math).GetMethod("Atan"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo18);
		}
		case 1214:
		{
			IMethodInfo methodInfo17 = BuiltinMethodInfo.FromMethodInfo(typeof(System.Math).GetMethod("Sinh"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo17);
		}
		case 1215:
		{
			IMethodInfo methodInfo16 = BuiltinMethodInfo.FromMethodInfo(typeof(System.Math).GetMethod("Cosh"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo16);
		}
		case 1216:
		{
			IMethodInfo methodInfo15 = BuiltinMethodInfo.FromMethodInfo(typeof(System.Math).GetMethod("Tanh"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo15);
		}
		case 1217:
		{
			IMethodInfo methodInfo14 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Asinh"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo14);
		}
		case 1218:
		{
			IMethodInfo methodInfo13 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Acosh"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo13);
		}
		case 1219:
		{
			IMethodInfo methodInfo12 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Atanh"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo12);
		}
		case 1220:
			return new SineAndCosine(parent, primitive.UniqueId);
		case 1209:
			return new NaturalLogarithm(parent, primitive.UniqueId);
		case 1210:
			return new LogarithmBase10(parent, primitive.UniqueId);
		case 1211:
			return new Exponential(parent, primitive.UniqueId);
		case 1212:
			return new PowerOf10(parent, primitive.UniqueId);
		case 1223:
			return new PowerOf2(parent, primitive.UniqueId);
		case 1213:
			return new PowerOfX(parent, primitive.UniqueId);
		case 23062:
			return new YthRootOfX(parent, primitive.UniqueId);
		case 1221:
			return new NaturalLogArgPlus1(parent, primitive.UniqueId);
		case 1222:
			return new ExponentialArgMinus1(parent, primitive.UniqueId);
		case 1224:
			return new LogarithmBaseX(parent, primitive.UniqueId);
		case 1225:
			return new LogarithmBase2(parent, primitive.UniqueId);
		case 1227:
		{
			IMethodInfo methodInfo11 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Sinc"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo11);
		}
		case 1228:
		{
			IMethodInfo methodInfo10 = BuiltinMethodInfo.FromMethodInfo(typeof(System.Math).GetMethod("Atan2"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo10);
		}
		case 1300:
			return new TickCount(parent, primitive.UniqueId);
		case 1502:
			return new StringLength(parent, primitive.UniqueId);
		case 1503:
			return new StringSubset(parent, primitive.UniqueId);
		case 1505:
			return new NumberToExponentialString(parent, primitive.UniqueId);
		case 1506:
			return new NumberToFractionalString(parent, primitive.UniqueId);
		case 1516:
			return new Select(parent, primitive.UniqueId);
		case 1534:
			return new ScanValue(parent, primitive.UniqueId);
		case 1535:
			return new MatchPattern(parent, primitive.UniqueId);
		case 1536:
			return new RotateString(parent, primitive.UniqueId);
		case 1537:
			return new ReverseString(parent, primitive.UniqueId);
		case 1600:
			return new GetDateOrTimeString(parent, primitive.UniqueId);
		case 1606:
			return new RotateLeftWithCarry(parent, primitive.UniqueId);
		case 1607:
			return new RotateRightWithCarry(parent, primitive.UniqueId);
		case 1809:
			return new ArraySize(parent, primitive.UniqueId);
		case 1814:
			return new NumberToBooleanArray(parent, primitive.UniqueId);
		case 1815:
			return new BooleanArrayToNumber(parent, primitive.UniqueId);
		case 1900:
			return new Reverse1DArray(parent, primitive.UniqueId);
		case 1901:
			return new Search1DArray(parent, primitive.UniqueId);
		case 1902:
			return new Transpose2DArray(parent, primitive.UniqueId);
		case 1903:
			return new AddArrayElements(parent, primitive.UniqueId);
		case 1904:
			return new MultiplyArrayElements(parent, primitive.UniqueId);
		case 1905:
			return new Interpolate1DArray(parent, primitive.UniqueId);
		case 1906:
			return new Rotate1DArray(parent, primitive.UniqueId);
		case 1907:
			return new ArrayMaxAndMin(parent, primitive.UniqueId);
		case 1908:
			return new Split1DArray(parent, primitive.UniqueId);
		case 1909:
			return new Threshold1DArray(parent, primitive.UniqueId);
		case 1910:
			return new OrArrayElements(parent, primitive.UniqueId);
		case 1911:
			return new AndArrayElements(parent, primitive.UniqueId);
		case 3913:
			return new ReplaceSubstring(parent, primitive.UniqueId);
		case 3914:
			return new SearchAndReplaceString(parent, primitive.UniqueId);
		case 8016:
			return new ToMoreSpecificClass(parent, primitive.UniqueId);
		case 23050:
		{
			IMethodInfo methodInfo9 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Acsc"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo9);
		}
		case 23051:
		{
			IMethodInfo methodInfo8 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Asec"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo8);
		}
		case 23052:
		{
			IMethodInfo methodInfo7 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Acot"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo7);
		}
		case 23053:
		{
			IMethodInfo methodInfo6 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Csch"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo6);
		}
		case 23054:
		{
			IMethodInfo methodInfo5 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Sech"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo5);
		}
		case 23055:
		{
			IMethodInfo methodInfo4 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Coth"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo4);
		}
		case 23056:
		{
			IMethodInfo methodInfo3 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Acsch"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo3);
		}
		case 23057:
		{
			IMethodInfo methodInfo2 = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Asech"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo2);
		}
		case 23058:
		{
			IMethodInfo methodInfo = BuiltinMethodInfo.FromMethodInfo(typeof(Trig).GetMethod("Acoth"));
			return new NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.MethodCall(parent, primitive.UniqueId, methodInfo);
		}
		case 23059:
			return new Square(parent, primitive.UniqueId);
		case 23063:
			return new IsEmptyArray(parent, primitive.UniqueId);
		case 1302:
			return new Wait(parent, primitive.UniqueId);
		default:
			throw new NotImplementedException("Primitive not implemented");
		}
	}
}

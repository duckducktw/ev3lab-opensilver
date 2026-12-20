using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.LabVIEW.Compiler;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Rxe;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "RXE", Justification = "TODO")]
public class RXECodeGenVisitor : CodeGenVisitor
{
	public RXECodeGenVisitor(ModuleBuilder builder)
		: base(builder)
	{
	}

	protected override void VisitDiagram(Diagram diagram)
	{
		ByteCodeGenerator byteCodeGenerator = null;
		int num = diagram.Nodes.Where((Node node) => node is ClumpEnd).Count();
		Node parentNode = diagram.ParentNode;
		bool flag = num > 0 || parentNode is VirtualInstrument;
		if (flag)
		{
			ClumpBuilder clumpBuilder = ((!ViBuilder.Clumps.ContainsKey(-diagram.ClumpId)) ? ViBuilder.DefineOrGetClump(-diagram.ClumpId) : ViBuilder.Clumps[-diagram.ClumpId]);
			Generator = clumpBuilder.CodeGenerator;
			byteCodeGenerator = Generator;
		}
		foreach (Node node in diagram.Nodes)
		{
			node.AcceptVisitor(this);
		}
		if (flag)
		{
			if (ViBuilder.IsSubVI && diagram.ParentNode is VirtualInstrument)
			{
				Generator.EmitCodeEnd("Return", ViBuilder.RootClump.CallingClumpStore);
			}
			else if (diagram.ParentNode is VirtualInstrument && num == 0)
			{
				byteCodeGenerator.EmitCodeEnd("CodeEnd");
			}
			else if (!(diagram.ParentNode is Loop) && !(diagram.ParentNode is FlatSequenceFrame) && !(diagram.ParentNode is CaseStructure))
			{
				Generator.EmitCodeEnd("CodeEnd");
			}
		}
	}

	protected override void VisitForLoop(ForLoop forLoop)
	{
		Label label = Generator.DefineLabel();
		foreach (LeftShiftRegister leftShiftRegister in forLoop.LeftShiftRegisters)
		{
			VisitLeftShiftRegister(leftShiftRegister);
		}
		DataBuilder dataBuilder = AllocMap.Find(forLoop.LoopIndex.GetInnerTerminal(0, 0));
		DataBuilder dataBuilder2 = AllocMap.Find(forLoop.LoopMax.GetInnerTerminal(0, 0));
		DataBuilder dataBuilder3 = ViBuilder.DefineLocal(dataBuilder2.BuilderType);
		Generator.Emit("Move", new List<object>
		{
			dataBuilder,
			ModuleBuilder.DefineConstant(0)
		}, isVarArg: false);
		Generator.Emit("Move", new List<object>
		{
			dataBuilder2,
			AllocMap.Find(forLoop.LoopMax.GetOuterTerminal(0))
		}, isVarArg: false);
		Generator.Emit("Subtract", new List<object>
		{
			dataBuilder3,
			dataBuilder2,
			ModuleBuilder.DefineConstant(1)
		}, isVarArg: false);
		int num = forLoop.Diagrams.First().Nodes.Where((Node node) => node is ClumpEnd).Count();
		if (num > 0)
		{
			int id = -forLoop.Diagrams.First().ClumpId;
			ClumpBuilder clumpBuilder = ViBuilder.DefineOrGetClump(id);
			DataBuilder callingClumpStore = ViBuilder.DefineLocal(BuiltinDataType.UInt32, null);
			clumpBuilder.CallingClumpStore = callingClumpStore;
			Generator.Emit("Call", clumpBuilder);
			ByteCodeGenerator generator = Generator;
			clumpBuilder.FireCount = 1;
			VisitStructure(forLoop);
			Label label2 = Generator.DefineLabel();
			Generator.Emit("CompareAndJump", label2, ConditionCode.GreaterThanOrEqualTo, dataBuilder, dataBuilder3);
			Generator.Emit("Add", new List<object>
			{
				dataBuilder,
				dataBuilder,
				ModuleBuilder.DefineConstant(1)
			}, isVarArg: false);
			Generator.Emit("RxeFinishClumpImmediate", clumpBuilder);
			Generator.MarkLabel(label2);
			Generator.EmitCodeEnd("CodeEnd");
			Generator = generator;
		}
		else
		{
			Generator.MarkLabel(label);
			VisitStructure(forLoop);
			Label label2 = Generator.DefineLabel();
			Generator.Emit("CompareAndJump", label2, ConditionCode.GreaterThanOrEqualTo, dataBuilder, dataBuilder3);
			Generator.Emit("Add", new List<object>
			{
				dataBuilder,
				dataBuilder,
				ModuleBuilder.DefineConstant(1)
			}, isVarArg: false);
			Generator.Emit("Jump", label);
			Generator.MarkLabel(label2);
		}
	}

	protected override void VisitWhileLoop(WhileLoop whileLoop)
	{
		Label label = Generator.DefineLabel();
		foreach (LeftShiftRegister leftShiftRegister in whileLoop.LeftShiftRegisters)
		{
			VisitLeftShiftRegister(leftShiftRegister);
		}
		List<object> list = new List<object>();
		DataBuilder item = AllocMap.Find(whileLoop.LoopIndex.GetInnerTerminal(0, 0));
		list.Add(item);
		list.Add(ModuleBuilder.DefineConstant(0));
		Generator.Emit("Move", list, isVarArg: false);
		int num = whileLoop.Diagrams.First().Nodes.Where((Node node) => node is ClumpEnd).Count();
		if (num > 0)
		{
			int id = -whileLoop.Diagrams.First().ClumpId;
			ClumpBuilder clumpBuilder = ViBuilder.DefineOrGetClump(id);
			DataBuilder callingClumpStore = ViBuilder.DefineLocal(BuiltinDataType.UInt32, null);
			clumpBuilder.CallingClumpStore = callingClumpStore;
			Generator.Emit("Call", clumpBuilder);
			ByteCodeGenerator generator = Generator;
			clumpBuilder.FireCount = 1;
			VisitStructure(whileLoop);
			VisitLoopCondition(whileLoop.LoopCondition);
			item = AllocMap.Find(whileLoop.LoopIndex.GetInnerTerminal(0, 0));
			list = new List<object>();
			list.Add(item);
			list.Add(item);
			list.Add(ModuleBuilder.DefineConstant(1));
			Generator.Emit("Add", list, isVarArg: false);
			Label label2 = Labels.Pop();
			Generator.Emit("RxeFinishClumpImmediate", clumpBuilder);
			Generator.MarkLabel(label2);
			Generator.EmitCodeEnd("Return", clumpBuilder.CallingClumpStore);
			Generator = generator;
		}
		else
		{
			Generator.MarkLabel(label);
			Labels.Push(label);
			VisitStructure(whileLoop);
			VisitLoopCondition(whileLoop.LoopCondition);
			item = AllocMap.Find(whileLoop.LoopIndex.GetInnerTerminal(0, 0));
			list = new List<object>();
			list.Add(item);
			list.Add(item);
			list.Add(ModuleBuilder.DefineConstant(1));
			Generator.Emit("Add", list, isVarArg: false);
			Label label3 = Labels.Pop();
			Labels.Pop();
			Generator.Emit("Jump", label);
			Generator.MarkLabel(label3);
		}
	}

	protected override void VisitCaseStructure(CaseStructure caseStructure)
	{
		Queue<Label> queue = new Queue<Label>();
		Label label = Generator.DefineLabel();
		ByteCodeGenerator generator = Generator;
		foreach (CaseSelectorRange range in caseStructure.Selector.Ranges)
		{
			if (range.DiagramIndex != caseStructure.Selector.DefaultDiagramIndex)
			{
				Label label2 = Generator.DefineLabel();
				queue.Enqueue(label2);
				if (range.Range.IsSingleValue)
				{
					Generator.Emit("CompareAndJump", label2, ConditionCode.EqualTo, AllocMap.Find(caseStructure.Selector.GetOuterTerminal(0)), AllocMap.Find(new KeyValuePair<CaseSelectorRange, CaseSelectorRangeBound>(range, CaseSelectorRangeBound.Low)));
					continue;
				}
				Label label3 = Generator.DefineLabel();
				DataBuilder arg = AllocMap.Find(new KeyValuePair<CaseSelectorRange, CaseSelectorRangeBound>(range, CaseSelectorRangeBound.Low));
				DataBuilder arg2 = AllocMap.Find(new KeyValuePair<CaseSelectorRange, CaseSelectorRangeBound>(range, CaseSelectorRangeBound.High));
				DataBuilder arg3 = AllocMap.Find(caseStructure.Selector.GetOuterTerminal(0));
				Generator.Emit("CompareAndJump", label3, ConditionCode.LessThan, arg3, arg);
				Generator.Emit("CompareAndJump", label3, ConditionCode.GreaterThan, arg3, arg2);
				Generator.Emit("Jump", label2);
				Generator.MarkLabel(label3);
			}
		}
		foreach (Diagram diagram in caseStructure.Diagrams)
		{
			if (diagram.Index == caseStructure.Selector.DefaultDiagramIndex)
			{
				CaseStructureHelper(diagram, caseStructure, generator, label, queue);
			}
		}
		foreach (Diagram diagram2 in caseStructure.Diagrams)
		{
			if (diagram2.Index != caseStructure.Selector.DefaultDiagramIndex)
			{
				CaseStructureHelper(diagram2, caseStructure, generator, label, queue);
			}
		}
		generator.MarkLabel(label);
	}

	private void CaseStructureHelper(Diagram diagram, CaseStructure caseStructure, ByteCodeGenerator localGenerator, Label endLabel, Queue<Label> labelQueue)
	{
		if (caseStructure.Selector.DefaultDiagramIndex != diagram.Index)
		{
			Label label = labelQueue.Dequeue();
			localGenerator.MarkLabel(label);
		}
		AttributeToken<Clump> namedAttributeToken = diagram.VI.GetNamedAttributeToken<Clump>("Clumper:Clump");
		Clump attribute = diagram.GetAttribute(namedAttributeToken);
		ClumpBuilder clumpBuilder = null;
		if (attribute.ClumpsOfDiagram.Count > 1)
		{
			int id = -diagram.ClumpId;
			clumpBuilder = ViBuilder.DefineOrGetClump(id);
			DataBuilder callingClumpStore = ViBuilder.DefineLocal(BuiltinDataType.UInt32, null);
			clumpBuilder.CallingClumpStore = callingClumpStore;
			localGenerator.Emit("Call", clumpBuilder);
			clumpBuilder.FireCount = 1;
		}
		diagram.AcceptVisitor(this);
		if (attribute.ClumpsOfDiagram.Count > 1)
		{
			Generator.EmitCodeEnd("Return", clumpBuilder.CallingClumpStore);
		}
		Generator = localGenerator;
		foreach (BorderNode borderNode in caseStructure.BorderNodes)
		{
			if (borderNode.Direction == Direction.Output)
			{
				List<object> list = new List<object>();
				list.Add(TermData(borderNode.GetOuterTerminal(0)));
				list.Add(TermData(borderNode.GetInnerTerminal(diagram.Index, 0)));
				localGenerator.Emit("Move", list, isVarArg: false);
			}
		}
		localGenerator.Emit("Jump", endLabel);
	}

	protected override void VisitClumpStart(ClumpStart clumpStart)
	{
		ClumpBuilder clumpBuilder = ViBuilder.DefineOrGetClump(clumpStart.ClumpId);
		Generator = clumpBuilder.CodeGenerator;
		foreach (Node orderUpstreamNode in clumpStart.OrderUpstreamNodes)
		{
			AttributeToken<Clump> namedAttributeToken = clumpStart.VI.GetNamedAttributeToken<Clump>("Clumper:Clump");
			Clump attribute = orderUpstreamNode.GetAttribute(namedAttributeToken);
			int key = ((!attribute.IsDiagramClump) ? orderUpstreamNode.ClumpId : (-1 * orderUpstreamNode.ClumpId));
			if (ViBuilder.Clumps.TryGetValue(key, out var value))
			{
				value._DependentList.Add(clumpBuilder);
				clumpBuilder.FireCount++;
			}
		}
	}

	protected override void VisitClumpEnd(ClumpEnd clumpEnd)
	{
		Generator.EmitCodeEnd("CodeEnd");
	}

	protected override void VisitFlatSequenceFrame(FlatSequenceFrame flatSequenceFrame)
	{
		ByteCodeGenerator generator = Generator;
		AttributeToken<Clump> namedAttributeToken = flatSequenceFrame.Diagram.VI.GetNamedAttributeToken<Clump>("Clumper:Clump");
		Clump attribute = flatSequenceFrame.Diagram.GetAttribute(namedAttributeToken);
		if (attribute.ClumpsOfDiagram.Count > 1)
		{
			int id = -flatSequenceFrame.Diagram.ClumpId;
			ClumpBuilder clumpBuilder = ViBuilder.DefineOrGetClump(id);
			DataBuilder callingClumpStore = ViBuilder.DefineLocal(BuiltinDataType.UInt32, null);
			clumpBuilder.CallingClumpStore = callingClumpStore;
			Generator.Emit("Call", clumpBuilder);
			clumpBuilder.FireCount = 1;
			base.VisitFlatSequenceFrame(flatSequenceFrame);
			Generator.EmitCodeEnd("Return", clumpBuilder.CallingClumpStore);
			Generator = generator;
		}
		else
		{
			base.VisitFlatSequenceFrame(flatSequenceFrame);
		}
	}

	protected override void VisitMethodCall(MethodCall methodCall)
	{
		VisitMethodCallHelper(methodCall, orderByType: false);
	}

	protected override void VisitScanFromStringNode(ScanFromStringNode scanFromStringNode)
	{
		List<object> list = new List<object>();
		list.Add(TermData(scanFromStringNode.GetElementOutputTerminal(0)));
		list.Add(TermData(scanFromStringNode.ScanOffsetTerminal));
		list.Add(TermData(scanFromStringNode.InputTerminal));
		list.Add(TermData(scanFromStringNode.ScanPositionTerminal));
		list.Add(TermData(scanFromStringNode.GetElementDefaultValueTerminal(0)));
		Generator.Emit("StringToNum", list, isVarArg: false);
	}

	protected override void VisitReplaceArraySubsetNode(ReplaceArraySubsetNode replaceArraySubsetNode)
	{
		if (replaceArraySubsetNode.NumberOfChunks > 1)
		{
			throw new NotImplementedException("No support for growing replace array subset node.  Use multiple nodes instead");
		}
		List<object> list = new List<object>();
		list.Add(TermData(replaceArraySubsetNode.ArrayOutTerminal));
		list.Add(TermData(replaceArraySubsetNode.ArrayInTerminal));
		list.Add(TermData(replaceArraySubsetNode.GetIndexTerminal(0, 0)));
		list.Add(TermData(replaceArraySubsetNode.GetElementTerminal(0)));
		Generator.Emit("ArrayReplaceSubset", list, isVarArg: false);
	}

	protected override void VisitInitializeArrayNode(InitializeArrayNode initializeArrayNode)
	{
		List<object> list = new List<object>();
		list.Add(TermData(initializeArrayNode.ArrayOutTerminal));
		list.Add(TermData(initializeArrayNode.ElementTerminal));
		list.Add(TermData(initializeArrayNode.GetDimensionTerminal(0)));
		Generator.Emit("ArrayInit", list, isVarArg: false);
	}

	protected override void VisitConcatenateNode(ConcatenateNode concatenateNode)
	{
		List<object> list = new List<object>();
		list.Add((short)(6 + concatenateNode.NumberOfInputs * 2));
		list.Add(TermData(concatenateNode.StringOutTerminal));
		for (int i = 0; i < concatenateNode.NumberOfInputs; i++)
		{
			list.Add(TermData(concatenateNode.GetInputTerminal(i)));
		}
		Generator.Emit("StringConcatenate", list, isVarArg: true);
	}

	protected override void VisitBuildArrayNode(BuildArrayNode buildArrayNode)
	{
		List<object> list = new List<object>();
		short num = (short)(6 + buildArrayNode.NumberOfInputs * 2);
		list.Add(num);
		list.Add(TermData(buildArrayNode.ArrayOutTerminal));
		for (int i = 0; i < buildArrayNode.NumberOfInputs; i++)
		{
			list.Add(TermData(buildArrayNode.GetInputTerminal(i)));
		}
		Generator.Emit("ArrayBuild", list, isVarArg: true);
	}

	protected override void VisitPrimitive(Primitive primitive)
	{
		if (primitive.ResourceId == 1180)
		{
			List<object> list = new List<object>();
			NumberToDecimalStringPrimitive numberToDecimalStringPrimitive = primitive as NumberToDecimalStringPrimitive;
			list.Add(TermData(numberToDecimalStringPrimitive.DecimalIntegerStringTerminal));
			list.Add(TermData(numberToDecimalStringPrimitive.NumberTerminal));
			Generator.Emit("ToString", list, isVarArg: false);
		}
		else
		{
			base.VisitPrimitive(primitive);
		}
	}
}

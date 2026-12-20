using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.Compiler;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.PBrick;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "PBR", Justification = "TODO")]
public class PBRCodeGenVisitor : CodeGenVisitor
{
	public PBRCodeGenVisitor(ModuleBuilder builder)
		: base(builder)
	{
	}

	protected override void VisitDiagram(Diagram diagram)
	{
		bool flag = diagram.ParentNode is VirtualInstrument;
		if (flag)
		{
			ClumpBuilder clumpBuilder = ViBuilder.DefineOrGetClump(-diagram.ClumpId);
			Generator = clumpBuilder.CodeGenerator;
		}
		foreach (Node node in diagram.Nodes)
		{
			node.AcceptVisitor(this);
		}
		if (flag)
		{
			if (ViBuilder.IsSubVI)
			{
				Generator.EmitCodeEnd("Return");
			}
			else
			{
				Generator.EmitCodeEnd("CodeEnd");
			}
		}
	}

	protected override void VisitLoop(Loop loop)
	{
		Label label = Generator.DefineLabel();
		foreach (LeftShiftRegister leftShiftRegister in loop.LeftShiftRegisters)
		{
			VisitLeftShiftRegister(leftShiftRegister);
		}
		List<object> list = new List<object>();
		DataBuilder item = AllocMap.Find(loop.LoopIndex.GetInnerTerminal(0, 0));
		list.Add(item);
		list.Add(ModuleBuilder.DefineConstant(0));
		Generator.Emit("Move", list, isVarArg: false);
		Generator.MarkLabel(label);
		Labels.Push(label);
		VisitStructure(loop);
		VisitLoopCondition(loop.LoopCondition);
		item = AllocMap.Find(loop.LoopIndex.GetInnerTerminal(0, 0));
		list = new List<object>();
		list.Add(item);
		list.Add(item);
		list.Add(ModuleBuilder.DefineConstant(1));
		Generator.Emit("Add", list, isVarArg: false);
		Label label2 = Labels.Pop();
		Labels.Pop();
		Generator.Emit("Jump", label);
		Generator.MarkLabel(label2);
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

	protected override void VisitCaseStructure(CaseStructure caseStructure)
	{
		Queue<Label> queue = new Queue<Label>();
		Label label = Generator.DefineLabel();
		foreach (CaseSelectorRange range in caseStructure.Selector.Ranges)
		{
			if (range.DiagramIndex != caseStructure.Selector.DefaultDiagramIndex)
			{
				Label label2 = Generator.DefineLabel();
				queue.Enqueue(label2);
				Terminal outerTerminal = caseStructure.Selector.GetOuterTerminal(0);
				if (outerTerminal.DataType == BuiltinDataType.String)
				{
					DataBuilder dataBuilder = ViBuilder.DefineLocal(BuiltinDataType.Int32);
					DataBuilder arg = ModuleBuilder.DefineConstant(1);
					List<object> list = new List<object>();
					list.Add((byte)3);
					list.Add(TermData(outerTerminal));
					list.Add((string)range.Range.LowValue + '\0');
					list.Add(dataBuilder);
					Generator.Emit(PBrickOpCode.opSTRING, list);
					Generator.Emit("CompareAndJump", label2, ConditionCode.EqualTo, dataBuilder, arg);
				}
				else
				{
					Generator.Emit("CompareAndJump", label2, ConditionCode.EqualTo, TermData(outerTerminal), AllocMap.Find(new KeyValuePair<CaseSelectorRange, CaseSelectorRangeBound>(range, CaseSelectorRangeBound.Low)));
				}
			}
		}
		foreach (Diagram diagram in caseStructure.Diagrams)
		{
			if (diagram.Index == caseStructure.Selector.DefaultDiagramIndex)
			{
				CaseStructureHelper(diagram, caseStructure, label, queue);
			}
		}
		foreach (Diagram diagram2 in caseStructure.Diagrams)
		{
			if (diagram2.Index != caseStructure.Selector.DefaultDiagramIndex)
			{
				CaseStructureHelper(diagram2, caseStructure, label, queue);
			}
		}
		Generator.MarkLabel(label);
	}

	private void CaseStructureHelper(Diagram diagram, CaseStructure caseStructure, Label endLabel, Queue<Label> labelQueue)
	{
		if (caseStructure.Selector.DefaultDiagramIndex != diagram.Index)
		{
			Label label = labelQueue.Dequeue();
			Generator.MarkLabel(label);
		}
		diagram.AcceptVisitor(this);
		foreach (BorderNode borderNode in caseStructure.BorderNodes)
		{
			if (borderNode.Direction == Direction.Output)
			{
				List<object> list = new List<object>();
				list.Add(TermData(borderNode.GetOuterTerminal(0)));
				list.Add(TermData(borderNode.GetInnerTerminal(diagram.Index, 0)));
				Generator.Emit("Move", list, isVarArg: false);
			}
		}
		Generator.Emit("Jump", endLabel);
	}

	protected override void VisitClumpStart(ClumpStart clumpStart)
	{
		AttributeToken<Clump> namedAttributeToken = clumpStart.VI.GetNamedAttributeToken<Clump>("Clumper:Clump");
		Clump attribute = clumpStart.GetAttribute(namedAttributeToken);
		int num = clumpStart.ClumpId;
		if (attribute.IsDiagramClump && ViBuilder.Clumps.ContainsKey(num * -1))
		{
			num *= -1;
		}
		Generator = ViBuilder.Clumps[num].CodeGenerator;
	}

	protected override void VisitClumpEnd(ClumpEnd clumpEnd)
	{
		if (clumpEnd.ClumpId == 1)
		{
			ViBuilder.FoundRootClump = true;
		}
		AttributeToken<Clump> namedAttributeToken = clumpEnd.VI.GetNamedAttributeToken<Clump>("Clumper:Clump");
		List<ClumpBuilder> list = new List<ClumpBuilder>();
		foreach (Node orderDownstreamNode in clumpEnd.OrderDownstreamNodes)
		{
			Clump attribute = orderDownstreamNode.GetAttribute(namedAttributeToken);
			if (!attribute.IsDiagramClump)
			{
				ClumpBuilder clumpBuilder = ViBuilder.DefineOrGetClump(orderDownstreamNode.ClumpId);
				Generator.Emit("ObjectTrigger", clumpBuilder);
				list.Add(clumpBuilder);
				clumpBuilder.FireCount++;
			}
		}
		foreach (ClumpBuilder item in list)
		{
			Generator.Emit("ObjectWait", item);
		}
		Clump attribute2 = clumpEnd.GetAttribute(namedAttributeToken);
		if (!attribute2.IsDiagramClump)
		{
			Generator.EmitCodeEnd("CodeEnd");
		}
		else if (!ViBuilder.FoundRootClump)
		{
			ViBuilder.Clumps.Add(-1 * clumpEnd.ClumpId, Generator.ParentClumpBuilder);
			ViBuilder.FoundRootClump = true;
		}
		if (!ViBuilder.Clumps.ContainsKey(clumpEnd.ClumpId))
		{
			ViBuilder.Clumps.Add(clumpEnd.ClumpId, Generator.ParentClumpBuilder);
		}
	}

	protected override void VisitMethodCall(MethodCall methodCall)
	{
		VisitMethodCallHelper(methodCall, orderByType: true);
	}

	protected override void VisitPrimitive(Primitive primitive)
	{
		if (primitive.ResourceId == 1102)
		{
			IsEqualPrimitive isEqualPrimitive = primitive as IsEqualPrimitive;
			DataBuilder dataBuilder = TermData(isEqualPrimitive.XTerminal);
			DataBuilder dataBuilder2 = TermData(isEqualPrimitive.YTerminal);
			if (dataBuilder.BuilderType.TypeCode == TypeCode.String && dataBuilder2.BuilderType.TypeCode == TypeCode.String)
			{
				List<object> list = new List<object>();
				list.Add((byte)3);
				list.Add(dataBuilder);
				list.Add(dataBuilder2);
				list.Add(TermData(isEqualPrimitive.IsXEqualToYTerminal));
				Generator.Emit(PBrickOpCode.opSTRING, list);
			}
			else
			{
				base.VisitPrimitive(primitive);
			}
		}
		else if (primitive.ResourceId == 1064)
		{
			List<object> list2 = new List<object>();
			NotPrimitive notPrimitive = primitive as NotPrimitive;
			list2.Add(TermData(notPrimitive.IsNotXTerminal));
			list2.Add(TermData(notPrimitive.XTerminal));
			list2.Add(1);
			Generator.Emit("Xor", list2, isVarArg: false);
		}
		else if (primitive.ResourceId == 1180)
		{
			List<object> list3 = new List<object>();
			NumberToDecimalStringPrimitive numberToDecimalStringPrimitive = primitive as NumberToDecimalStringPrimitive;
			list3.Add(TermData(numberToDecimalStringPrimitive.DecimalIntegerStringTerminal));
			list3.Add(TermData(numberToDecimalStringPrimitive.NumberTerminal));
			list3.Add(TermData(numberToDecimalStringPrimitive.WidthTerminal));
			if (TermData(numberToDecimalStringPrimitive.NumberTerminal).BuilderType != BuiltinDataType.Single)
			{
				throw new NotImplementedException("Cannot convert integers to strings, use single instead");
			}
			list3.Add(4);
			Generator.Emit("ToString", list3, isVarArg: false);
		}
		else if (primitive.ResourceId == 1302)
		{
			WaitPrimitive waitPrimitive = primitive as WaitPrimitive;
			List<object> list4 = new List<object>();
			list4.Add(TermData(waitPrimitive.MillisecondTimerValueTerminal));
			list4.Add(TermData(waitPrimitive.MillisecondsToWaitTerminal));
			Generator.Emit("PbrTimerWait", list4, isVarArg: false);
			list4 = new List<object>();
			list4.Add(TermData(waitPrimitive.MillisecondTimerValueTerminal));
			Generator.Emit("PbrTimerReady", list4, isVarArg: false);
		}
		else
		{
			base.VisitPrimitive(primitive);
		}
	}

	protected override void VisitInsertIntoArrayNode(InsertIntoArrayNode insertIntoArrayNode)
	{
		List<object> list = new List<object>();
		list.Add(TermData(insertIntoArrayNode.ArrayOutTerminal));
		list.Add(TermData(insertIntoArrayNode.ArrayInTerminal));
		Generator.Emit("Move", list, isVarArg: false);
		list = new List<object>();
		list.Add(TermData(insertIntoArrayNode.ArrayOutTerminal));
		list.Add(TermData(insertIntoArrayNode.GetIndexTerminal(0)));
		list.Add(insertIntoArrayNode.NumberOfElements);
		for (int i = 0; i < insertIntoArrayNode.NumberOfElements; i++)
		{
			list.Add(TermData(insertIntoArrayNode.GetElementTerminal(i)));
		}
		Generator.Emit(PBrickOpCode.opArrayInitF, list);
	}

	protected override void VisitReplaceArraySubsetNode(ReplaceArraySubsetNode replaceArraySubsetNode)
	{
		List<object> list = new List<object>();
		list.Add(TermData(replaceArraySubsetNode.ArrayOutTerminal));
		list.Add(TermData(replaceArraySubsetNode.ArrayInTerminal));
		Generator.Emit("Move", list, isVarArg: false);
		list = new List<object>();
		list.Add(TermData(replaceArraySubsetNode.GetElementTerminal(0)));
		list.Add(TermData(replaceArraySubsetNode.ArrayOutTerminal));
		list.Add(TermData(replaceArraySubsetNode.GetIndexTerminal(0, 0)));
		Generator.Emit("ArrayInsertElement", list, isVarArg: false);
	}

	protected override void VisitBuildArrayNode(BuildArrayNode buildArrayNode)
	{
		List<object> list = new List<object>();
		list.Add(TermData(buildArrayNode.ArrayOutTerminal));
		list.Add(TermData(buildArrayNode.GetInputTerminal(0)));
		Generator.Emit("Move", list, isVarArg: false);
		list = new List<object>();
		list.Add(TermData(buildArrayNode.GetInputTerminal(1)));
		list.Add(TermData(buildArrayNode.ArrayOutTerminal));
		Generator.Emit("ArrayBuild", list, isVarArg: false);
	}

	protected override void VisitConcatenateNode(ConcatenateNode concatenateNode)
	{
		if (concatenateNode.NumberOfInputs > 2)
		{
			throw new NotSupportedException("Multiple concatenations not supported.  Use multiple nodes instead");
		}
		List<object> list = new List<object>();
		list.Add(TermData(concatenateNode.GetInputTerminal(0)));
		list.Add(TermData(concatenateNode.GetInputTerminal(1)));
		list.Add(TermData(concatenateNode.StringOutTerminal));
		Generator.Emit(PBrickOpCode.opStringConcat, list);
	}
}

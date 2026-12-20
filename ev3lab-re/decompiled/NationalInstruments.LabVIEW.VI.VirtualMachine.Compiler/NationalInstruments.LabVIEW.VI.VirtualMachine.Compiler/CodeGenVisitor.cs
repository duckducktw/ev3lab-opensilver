using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Rxe;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public class CodeGenVisitor : NodeVisitor
{
	private Dictionary<int, ConditionCode> _comparisonCodeMap;

	private Dictionary<int, string> _primitiveCodeMap;

	public bool SupportExecutionHighlight { get; set; }

	protected ModuleBuilder ModuleBuilder { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Alloc", Justification = "TODO")]
	protected AllocatorDictionary AllocMap { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
	protected ViBuilder ViBuilder { get; set; }

	protected ByteCodeGenerator Generator { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	protected Stack<Label> Labels { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Hilight", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	public void GenExHilight(Node node, bool nodeBegin)
	{
		if (SupportExecutionHighlight && node.SourceNodeId != null && node.VI.HasNamedBaseAttributeToken("HasExecutionHighlighting"))
		{
			SparseAttributeToken<bool> namedSparseAttributeToken = node.VI.GetNamedSparseAttributeToken<bool>("HasExecutionHighlighting");
			if (node.HasAttribute(namedSparseAttributeToken) && node.GetAttribute(namedSparseAttributeToken))
			{
				string sourceId = (nodeBegin ? "EHBegin:" : "EHEnd:") + node.VI.Name + ":" + node.SourceNodeId;
				List<object> list = new List<object>();
				DataBuilder item = ModuleBuilder.DefinePerformanceCounter(sourceId);
				list.Add(item);
				list.Add(item);
				list.Add(ModuleBuilder.DefineConstant(1));
				Generator.Emit("Add", list, isVarArg: false);
			}
		}
	}

	public CodeGenVisitor(ModuleBuilder builder)
	{
		ModuleBuilder = builder;
		AllocMap = builder.AllocatorDictionary;
		Labels = new Stack<Label>();
		_comparisonCodeMap = new Dictionary<int, ConditionCode>();
		_primitiveCodeMap = new Dictionary<int, string>();
		_comparisonCodeMap.Add(1113, ConditionCode.EqualTo);
		_comparisonCodeMap.Add(1102, ConditionCode.EqualTo);
		_comparisonCodeMap.Add(1116, ConditionCode.NotEqualTo);
		_comparisonCodeMap.Add(1105, ConditionCode.NotEqualTo);
		_comparisonCodeMap.Add(1110, ConditionCode.GreaterThan);
		_comparisonCodeMap.Add(1117, ConditionCode.GreaterThan);
		_comparisonCodeMap.Add(1103, ConditionCode.GreaterThanOrEqualTo);
		_comparisonCodeMap.Add(1114, ConditionCode.GreaterThanOrEqualTo);
		_comparisonCodeMap.Add(1118, ConditionCode.LessThan);
		_comparisonCodeMap.Add(1111, ConditionCode.LessThan);
		_comparisonCodeMap.Add(1115, ConditionCode.LessThanOrEqualTo);
		_comparisonCodeMap.Add(1104, ConditionCode.LessThanOrEqualTo);
		_primitiveCodeMap.Add(1200, "Sine");
		_primitiveCodeMap.Add(1201, "Cosine");
		_primitiveCodeMap.Add(1202, "Tangent");
		_primitiveCodeMap.Add(1207, "InverseCosine");
		_primitiveCodeMap.Add(1206, "InverseSine");
		_primitiveCodeMap.Add(1208, "InverseTangent");
		_primitiveCodeMap.Add(1055, "Round");
		_primitiveCodeMap.Add(1075, "RoundDown");
		_primitiveCodeMap.Add(1076, "RoundUp");
		_primitiveCodeMap.Add(1209, "Ln");
		_primitiveCodeMap.Add(1210, "Log");
	}

	protected override void VisitNode(Node node)
	{
	}

	protected override void VisitVirtualInstrument(NationalInstruments.LabVIEW.DFIR.VirtualInstrument virtualInstrument)
	{
		ViBuilder = ModuleBuilder.ViBuilders[virtualInstrument.Name];
		virtualInstrument.Diagrams[0].AcceptVisitor(this);
	}

	protected override void VisitFormatIntoStringNode(FormatIntoStringNode formatIntoStringNode)
	{
		List<object> list = new List<object>();
		list.Add(TermData(formatIntoStringNode.OutputTerminal));
		list.Add(TermData(formatIntoStringNode.GetElementInputTerminal(0)));
		Generator.Emit("ToString", list, isVarArg: false);
	}

	protected override void VisitScanFromStringNode(ScanFromStringNode scanFromStringNode)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	protected DataBuilder TermData(Terminal t)
	{
		DataBuilder dataBuilder = AllocMap.Find(t);
		LogicException.Assert(dataBuilder != null);
		return dataBuilder;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	protected override void VisitPrimitive(NationalInstruments.LabVIEW.DFIR.Primitive primitive)
	{
		List<object> list = new List<object>();
		switch (primitive.ResourceId)
		{
		case 1052:
		{
			MultiplyPrimitive multiplyPrimitive = primitive as MultiplyPrimitive;
			list.Add(TermData(multiplyPrimitive.XTimesYTerminal));
			list.Add(TermData(multiplyPrimitive.XTerminal));
			list.Add(TermData(multiplyPrimitive.YTerminal));
			Generator.Emit("Multiply", list, isVarArg: false);
			break;
		}
		case 1051:
		{
			SubtractPrimitive subtractPrimitive = primitive as SubtractPrimitive;
			list.Add(TermData(subtractPrimitive.XMinusYTerminal));
			list.Add(TermData(subtractPrimitive.XTerminal));
			list.Add(TermData(subtractPrimitive.YTerminal));
			Generator.Emit("Subtract", list, isVarArg: false);
			break;
		}
		case 1050:
		{
			AddPrimitive addPrimitive = primitive as AddPrimitive;
			list.Add(TermData(addPrimitive.XPlusYTerminal));
			list.Add(TermData(addPrimitive.XTerminal));
			list.Add(TermData(addPrimitive.YTerminal));
			Generator.Emit("Add", list, isVarArg: false);
			break;
		}
		case 1053:
		{
			DividePrimitive dividePrimitive = primitive as DividePrimitive;
			list.Add(TermData(dividePrimitive.XOrYTerminal));
			list.Add(TermData(dividePrimitive.XTerminal));
			list.Add(TermData(dividePrimitive.YTerminal));
			Generator.Emit("Divide", list, isVarArg: false);
			break;
		}
		case 1213:
		{
			PowerOfXPrimitive powerOfXPrimitive = primitive as PowerOfXPrimitive;
			list.Add(TermData(powerOfXPrimitive.XToTheYTerminal));
			list.Add(TermData(powerOfXPrimitive.XTerminal));
			list.Add(TermData(powerOfXPrimitive.YTerminal));
			Generator.Emit("Exponent", list, isVarArg: false);
			break;
		}
		case 1302:
		{
			WaitPrimitive waitPrimitive = primitive as WaitPrimitive;
			list.Add(TermData(waitPrimitive.MillisecondsToWaitTerminal));
			list.Add(TermData(waitPrimitive.MillisecondTimerValueTerminal));
			Generator.Emit("WaitMilliseconds", list, isVarArg: false);
			break;
		}
		case 1102:
		case 1103:
		case 1104:
		case 1105:
		case 1110:
		case 1111:
		{
			list = PutTerminalsInListHelper(primitive);
			ConditionCode conditionCode = _comparisonCodeMap[primitive.ResourceId];
			Generator.Emit("Compare", conditionCode, (DataBuilder)list[0], (DataBuilder)list[2], (DataBuilder)list[1]);
			break;
		}
		case 1108:
		{
			MaxAndMinPrimitive maxAndMinPrimitive = primitive as MaxAndMinPrimitive;
			Label label2 = Generator.DefineLabel();
			Label label3 = Generator.DefineLabel();
			Generator.Emit("CompareAndJump", label2, ConditionCode.GreaterThanOrEqualTo, TermData(maxAndMinPrimitive.XTerminal), TermData(maxAndMinPrimitive.YTerminal));
			Generator.Emit("Move", new List<object>
			{
				TermData(maxAndMinPrimitive.MaxTerminal),
				TermData(maxAndMinPrimitive.YTerminal)
			}, isVarArg: false);
			Generator.Emit("Move", new List<object>
			{
				TermData(maxAndMinPrimitive.MinTerminal),
				TermData(maxAndMinPrimitive.XTerminal)
			}, isVarArg: false);
			Generator.Emit("Jump", label3);
			Generator.MarkLabel(label2);
			Generator.Emit("Move", new List<object>
			{
				TermData(maxAndMinPrimitive.MaxTerminal),
				TermData(maxAndMinPrimitive.XTerminal)
			}, isVarArg: false);
			Generator.Emit("Move", new List<object>
			{
				TermData(maxAndMinPrimitive.MinTerminal),
				TermData(maxAndMinPrimitive.YTerminal)
			}, isVarArg: false);
			Generator.MarkLabel(label3);
			break;
		}
		case 1113:
		case 1114:
		case 1115:
		case 1116:
		case 1117:
		case 1118:
		{
			list = PutTerminalsInListHelper(primitive);
			list.Add(ModuleBuilder.DefineConstant(0));
			ConditionCode conditionCode = _comparisonCodeMap[primitive.ResourceId];
			Generator.Emit("Compare", conditionCode, (DataBuilder)list[0], (DataBuilder)list[1], (DataBuilder)list[2]);
			break;
		}
		case 1056:
		{
			QuotientAndRemainderPrimitive quotientAndRemainderPrimitive = primitive as QuotientAndRemainderPrimitive;
			list.Add(TermData(quotientAndRemainderPrimitive.QuotientTerminal));
			list.Add(TermData(quotientAndRemainderPrimitive.XTerminal));
			list.Add(TermData(quotientAndRemainderPrimitive.YTerminal));
			Generator.Emit("Divide", list, isVarArg: false);
			list = new List<object>();
			list.Add(TermData(quotientAndRemainderPrimitive.RemainderTerminal));
			list.Add(TermData(quotientAndRemainderPrimitive.XTerminal));
			list.Add(TermData(quotientAndRemainderPrimitive.YTerminal));
			Generator.Emit("Modulo", list, isVarArg: false);
			break;
		}
		case 1062:
		{
			OrPrimitive orPrimitive = primitive as OrPrimitive;
			list.Add(TermData(orPrimitive.IsXOrYTerminal));
			list.Add(TermData(orPrimitive.XTerminal));
			list.Add(TermData(orPrimitive.YTerminal));
			Generator.Emit("Or", list, isVarArg: false);
			break;
		}
		case 1061:
		{
			AndPrimitive andPrimitive = primitive as AndPrimitive;
			list.Add(TermData(andPrimitive.IsXAndYTerminal));
			list.Add(TermData(andPrimitive.XTerminal));
			list.Add(TermData(andPrimitive.YTerminal));
			Generator.Emit("And", list, isVarArg: false);
			break;
		}
		case 1064:
		{
			NotPrimitive notPrimitive = primitive as NotPrimitive;
			list.Add(TermData(notPrimitive.IsNotXTerminal));
			list.Add(TermData(notPrimitive.XTerminal));
			Generator.Emit("Not", list, isVarArg: false);
			break;
		}
		case 1063:
		{
			ExclusiveOrPrimitive exclusiveOrPrimitive = primitive as ExclusiveOrPrimitive;
			list.Add(TermData(exclusiveOrPrimitive.IsXXorYTerminal));
			list.Add(TermData(exclusiveOrPrimitive.XTerminal));
			list.Add(TermData(exclusiveOrPrimitive.YTerminal));
			Generator.Emit("Xor", list, isVarArg: false);
			break;
		}
		case 1073:
		{
			NotExclusiveOrPrimitive notExclusiveOrPrimitive = primitive as NotExclusiveOrPrimitive;
			list.Add(TermData(notExclusiveOrPrimitive.IsNotXXorYTerminal));
			list.Add(TermData(notExclusiveOrPrimitive.XTerminal));
			list.Add(TermData(notExclusiveOrPrimitive.YTerminal));
			Generator.Emit("Xor", list, isVarArg: false);
			break;
		}
		case 1072:
		{
			NotOrPrimitive notOrPrimitive = primitive as NotOrPrimitive;
			list.Add(TermData(notOrPrimitive.IsNotXOrYTerminal));
			list.Add(TermData(notOrPrimitive.XTerminal));
			list.Add(TermData(notOrPrimitive.YTerminal));
			Generator.Emit("Or", list, isVarArg: false);
			break;
		}
		case 1071:
		{
			NotAndPrimitive notAndPrimitive = primitive as NotAndPrimitive;
			list.Add(TermData(notAndPrimitive.IsNotXAndYTerminal));
			list.Add(TermData(notAndPrimitive.XTerminal));
			list.Add(TermData(notAndPrimitive.YTerminal));
			Generator.Emit("And", list, isVarArg: false);
			break;
		}
		case 1516:
		{
			SelectPrimitive selectPrimitive = primitive as SelectPrimitive;
			Label label = Generator.DefineLabel();
			list.Add(TermData(selectPrimitive.SelectTrueOrFalseTerminal));
			list.Add(TermData(selectPrimitive.FTerminal));
			Generator.Emit("Move", list, isVarArg: false);
			Generator.Emit("TestAndJump", label, ConditionCode.EqualTo, TermData(selectPrimitive.STerminal));
			list = new List<object>();
			list.Add(TermData(selectPrimitive.SelectTrueOrFalseTerminal));
			list.Add(TermData(selectPrimitive.TTerminal));
			Generator.Emit("Move", list, isVarArg: false);
			Generator.MarkLabel(label);
			break;
		}
		case 1809:
		{
			ArraySizePrimitive arraySizePrimitive = primitive as ArraySizePrimitive;
			list.Add(TermData(arraySizePrimitive.SizeTerminal));
			list.Add(TermData(arraySizePrimitive.ArrayTerminal));
			Generator.Emit("ArraySize", list, isVarArg: false);
			break;
		}
		case 1503:
		{
			StringSubsetPrimitive stringSubsetPrimitive = primitive as StringSubsetPrimitive;
			list.Add(TermData(stringSubsetPrimitive.SubstringTerminal));
			list.Add(TermData(stringSubsetPrimitive.StringTerminal));
			list.Add(TermData(stringSubsetPrimitive.OffsetTerminal));
			DataBuilder dataBuilder = AllocMap.Find(stringSubsetPrimitive.LengthTerminal);
			if (dataBuilder != null)
			{
				list.Add(dataBuilder);
			}
			else
			{
				list.Add((short)(-1));
			}
			Generator.Emit("StringSubset", list, isVarArg: false);
			break;
		}
		case 1502:
		{
			StringLengthPrimitive stringLengthPrimitive = primitive as StringLengthPrimitive;
			list.Add(TermData(stringLengthPrimitive.LengthTerminal));
			list.Add(TermData(stringLengthPrimitive.StringTerminal));
			Generator.Emit("ArraySize", list, isVarArg: false);
			list = new List<object>();
			list.Add(TermData(stringLengthPrimitive.LengthTerminal));
			list.Add(TermData(stringLengthPrimitive.LengthTerminal));
			list.Add(ModuleBuilder.DefineConstant(1));
			Generator.Emit("Subtract", list, isVarArg: false);
			break;
		}
		case 1608:
			list = PutTerminalsInListHelper(primitive);
			Generator.Emit("StringToByteArray", list, isVarArg: false);
			break;
		case 1140:
		case 1141:
		case 1142:
		case 1143:
		case 1144:
		case 1145:
		case 1146:
		case 1147:
			list.Add(TermData(primitive.Terminals[0]));
			list.Add(TermData(primitive.Terminals[1]));
			Generator.Emit("Move", list, isVarArg: false);
			break;
		case 1060:
			foreach (Terminal terminal in primitive.Terminals)
			{
				list.Add(TermData(terminal));
			}
			Generator.Emit("Sqrt", list, isVarArg: false);
			break;
		case 1054:
			foreach (Terminal terminal2 in primitive.Terminals)
			{
				list.Add(TermData(terminal2));
			}
			Generator.Emit("AbsoluteValue", list, isVarArg: false);
			break;
		case 1057:
		{
			IncrementPrimitive incrementPrimitive = primitive as IncrementPrimitive;
			list = PutTerminalsInListHelper(primitive);
			list.Add(ModuleBuilder.DefineConstant(TermData(incrementPrimitive.XTerminal).BuilderType, 1.0));
			Generator.Emit("Add", list, isVarArg: false);
			break;
		}
		case 1058:
		{
			DecrementPrimitive decrementPrimitive = primitive as DecrementPrimitive;
			list = PutTerminalsInListHelper(primitive);
			list.Add(ModuleBuilder.DefineConstant(TermData(decrementPrimitive.XTerminal).BuilderType, 1.0));
			Generator.Emit("Subtract", list, isVarArg: false);
			break;
		}
		case 1069:
		{
			NegatePrimitive negatePrimitive = primitive as NegatePrimitive;
			list.Add(TermData(negatePrimitive.MinusXTerminal));
			list.Add(ModuleBuilder.DefineConstant(TermData(negatePrimitive.XTerminal).BuilderType, 0.0));
			list.Add(TermData(negatePrimitive.XTerminal));
			Generator.Emit("Subtract", list, isVarArg: false);
			break;
		}
		case 1055:
		case 1075:
		case 1076:
		case 1200:
		case 1201:
		case 1202:
		case 1206:
		case 1207:
		case 1208:
		case 1209:
		case 1210:
		{
			list = PutTerminalsInListHelper(primitive);
			string opName = _primitiveCodeMap[primitive.ResourceId];
			Generator.Emit(opName, list, isVarArg: false);
			break;
		}
		default:
			throw new NotImplementedException("Primitive Node " + primitive.ToString() + " not yet supported.  Go tell Thomas to add it");
		}
		switch (primitive.ResourceId)
		{
		case 1071:
		case 1072:
		case 1073:
			list = new List<object>();
			list.Add(TermData(primitive.Terminals[0]));
			list.Add(TermData(primitive.Terminals[0]));
			Generator.Emit("Not", list, isVarArg: false);
			break;
		}
	}

	private List<object> PutTerminalsInListHelper(Node node)
	{
		List<object> list = new List<object>();
		foreach (Terminal terminal in node.Terminals)
		{
			list.Add(TermData(terminal));
		}
		return list;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "OK")]
	private void VisitCustomTargetMnemonicMethodCall(NationalInstruments.LabVIEW.DFIR.MethodCall methodCall, string opName)
	{
		List<object> list = new List<object>();
		List<object> list2;
		switch (opName)
		{
		case "RxeSetOut":
		{
			MethodBase compiledMethod = methodCall.Overloads[methodCall.ResolvedOverload].CompiledMethod;
			ParameterInfo[] parameters = compiledMethod.GetParameters();
			DataBuilder item = TermData(methodCall.Terminals[0]);
			List<object> list3 = new List<object>();
			list3.Add(item);
			for (int j = 2; j < methodCall.Terminals.Count; j++)
			{
				Terminal terminal = methodCall.Terminals[j];
				if (terminal.Direction == Direction.Input)
				{
					object[] customAttributes2 = parameters[j - 1].GetCustomAttributes(typeof(RxePropertyId), inherit: false);
					LogicException.Assert(customAttributes2.Length == 1);
					short value3 = (customAttributes2[0] as RxePropertyId).Value;
					list3.Add(value3);
					list3.Add(TermData(terminal));
				}
			}
			list3.Insert(0, (short)((list3.Count + 2) * 2));
			Generator.Emit("RxeSetOut", list3, isVarArg: true);
			return;
		}
		case "RxeGetOut":
		case "RxeGetIn":
		case "RxeSetIn":
		{
			MethodBase compiledMethod2 = methodCall.Overloads[methodCall.ResolvedOverload].CompiledMethod;
			ParameterInfo[] parameters2 = compiledMethod2.GetParameters();
			DataBuilder item2 = TermData(methodCall.Terminals[0]);
			for (int k = 2; k < methodCall.Terminals.Count; k++)
			{
				object[] customAttributes3 = parameters2[k - 1].GetCustomAttributes(typeof(RxePropertyId), inherit: false);
				LogicException.Assert(customAttributes3.Length == 1);
				short value4 = (customAttributes3[0] as RxePropertyId).Value;
				List<object> list4 = new List<object>();
				list4.Add(TermData(methodCall.Terminals[k]));
				list4.Add(item2);
				list4.Add(value4);
				if (!opName.Equals("RxeGetIn") || methodCall.Terminals[k].IsConnected)
				{
					Generator.Emit(opName, list4, isVarArg: false);
				}
			}
			return;
		}
		case "Wait":
		{
			ReadOnlyCollection<Terminal> terminals = methodCall.Terminals;
			list.Add(TermData(terminals[1]));
			list.Add(TermData(terminals[0]));
			Generator.Emit(opName, list, isVarArg: false);
			return;
		}
		case "RxeSysCall":
		{
			IMethodInfo methodInfo = (IMethodInfo)methodCall.Overloads[methodCall.ResolvedOverload];
			object[] customAttributes = methodInfo.GetCustomAttributes(typeof(RxeSysCallId), inherit: false);
			RxeSysCall value2 = (customAttributes[0] as RxeSysCallId).Value;
			DataBuilder paramBlock = RXESysCallClusterHelper.CreateParamBlock(ModuleBuilder, value2, out var terminalMatchingDBList);
			RXESysCallHelperCopyIns(methodCall, terminalMatchingDBList);
			Generator.Emit(opName, (ushort)value2, paramBlock);
			RXESysCallHelperCopyOuts(methodCall, terminalMatchingDBList);
			return;
		}
		case "PbrInputRead":
		case "PbrUIWrite":
		case "PbrUIFlush":
		case "PbrTimerReady":
		case "PbrTimerWait":
			LogicException.Assert(assertion: false, "PBR methods should use the PBrickOpCodeId attribute, not custom target mnemonic");
			return;
		case "RxeGetTick":
		case "RxeStopProgram":
			list2 = new List<object>();
			foreach (Terminal terminal2 in methodCall.Terminals)
			{
				list2.Add(TermData(terminal2));
			}
			Generator.Emit(opName, list2, isVarArg: false);
			return;
		case "Global":
			throw new NotImplementedException("This method of global variables is deprecated and will be deleted.  Use configurableGlobals");
		case "StartBlock":
			GenExHilight(methodCall, nodeBegin: true);
			list2 = new List<object>();
			list2.Add(TermData(methodCall.Terminals[0]));
			list2.Add(AllocMap.Find("StartBlock:" + methodCall.VI.Name + ":" + methodCall.SourceNodeId));
			Generator.Emit("Move", list2, isVarArg: false);
			GenExHilight(methodCall, nodeBegin: false);
			return;
		case "PBrickDatalog":
		{
			DataBuilder dataBuilder = TermData(methodCall.Terminals[2]);
			byte b = (byte)dataBuilder.Value;
			int num = methodCall.Terminals.Count - 4;
			int num2 = b - num;
			if (num > 0)
			{
				list2 = new List<object>();
				list2.Add(TermData(methodCall.Terminals[3]));
				list2.Add((int)b);
				Generator.Emit(PBrickOpCode.opArrayResize, list2);
				for (int i = 0; i < num; i++)
				{
					list2 = new List<object>();
					list2.Add(TermData(methodCall.Terminals[3]));
					list2.Add(num2 + i);
					list2.Add(TermData(methodCall.Terminals[4 + i]));
					Generator.Emit(PBrickOpCode.opARRAYWRITE, list2);
				}
			}
			list2 = new List<object>();
			list2.Add(TermData(methodCall.Terminals[0]));
			list2.Add(TermData(methodCall.Terminals[1]));
			list2.Add(TermData(methodCall.Terminals[2]));
			list2.Add(TermData(methodCall.Terminals[3]));
			Generator.Emit(PBrickOpCode.opFileWriteLog, list2);
			DataBuilder dataBuilder2 = TermData(methodCall.Terminals[3]);
			DataBuilder value = null;
			string key = "SpicyData-6098ae33-6797-43c8-8cb3-38b9e96de08f" + dataBuilder2.BuilderType.ToString();
			if (!ModuleBuilder.AllocatorDictionary.TryGetValue(key, out value))
			{
				value = ModuleBuilder.DefineGlobal(dataBuilder2.BuilderType, null);
				ModuleBuilder.AllocatorDictionary.Add(key, value);
			}
			list2 = new List<object>();
			list2.Add(value);
			list2.Add(dataBuilder2);
			Generator.Emit("Move", list2, isVarArg: false);
			return;
		}
		}
		list2 = new List<object>();
		foreach (Terminal terminal3 in methodCall.Terminals)
		{
			if (terminal3.Direction == Direction.Input)
			{
				list2.Add(TermData(terminal3));
			}
		}
		Generator.Emit(opName, list2, isVarArg: false);
	}

	private void RXESysCallHelperCopyIns(NationalInstruments.LabVIEW.DFIR.MethodCall methodCall, List<DataBuilder> parameters)
	{
		for (int i = 0; i < methodCall.Terminals.Count; i++)
		{
			Terminal terminal = methodCall.Terminals[i];
			DataBuilder dataBuilder = AllocMap.Find(terminal);
			if (dataBuilder != null)
			{
				DataBuilder item = parameters[i];
				if (terminal.Direction == Direction.Input)
				{
					List<object> list = new List<object>();
					list.Add(item);
					list.Add(AllocMap.Find(terminal));
					Generator.Emit("Move", list, isVarArg: false);
				}
			}
		}
	}

	private void RXESysCallHelperCopyOuts(NationalInstruments.LabVIEW.DFIR.MethodCall methodCall, List<DataBuilder> parameters)
	{
		for (int i = 0; i < methodCall.Terminals.Count; i++)
		{
			Terminal terminal = methodCall.Terminals[i];
			DataBuilder dataBuilder = AllocMap.Find(terminal);
			if (dataBuilder != null)
			{
				DataBuilder item = parameters[i];
				if (terminal.Direction == Direction.Output)
				{
					List<object> list = new List<object>();
					list.Add(AllocMap.Find(terminal));
					list.Add(item);
					Generator.Emit("Move", list, isVarArg: false);
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	protected void VisitMethodCallHelper(NationalInstruments.LabVIEW.DFIR.MethodCall methodCall, bool orderByType)
	{
		IDataType dataType = X3SequenceWireDataType.DataType;
		IMethodInfo methodInfo = (IMethodInfo)methodCall.Overloads[methodCall.ResolvedOverload];
		object[] customAttributes = methodInfo.GetCustomAttributes(typeof(CustomTargetMnemonic), inherit: false);
		object[] customAttributes2 = methodInfo.GetCustomAttributes(typeof(PBrickOpCodeId), inherit: false);
		if (customAttributes.Length == 1)
		{
			string value = (customAttributes[0] as CustomTargetMnemonic).Value;
			VisitCustomTargetMnemonicMethodCall(methodCall, value);
			return;
		}
		if (customAttributes2.Length == 1)
		{
			List<object> list = new List<object>();
			foreach (Terminal terminal in methodCall.Terminals)
			{
				list.Add(TermData(terminal));
			}
			PBrickOpCode value2 = (customAttributes2[0] as PBrickOpCodeId).Value;
			Generator.Emit(value2, list);
			return;
		}
		if (customAttributes.Length == 0)
		{
			GenExHilight(methodCall, nodeBegin: true);
			IMethodBase methodBase = methodCall.Overloads[methodCall.ResolvedOverload];
			NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument = methodBase as NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument;
			string name = virtualInstrument.Name.ToString();
			ViBuilder viBuilder = ModuleBuilder.CreateOrGetVI(name, virtualInstrument.IsReentrant);
			viBuilder.IsSubVI = true;
			List<Parameter> list2 = new List<Parameter>();
			foreach (Terminal terminal2 in methodCall.Terminals)
			{
				if (terminal2.DataType != dataType)
				{
					DataBuilder db = AllocMap.Find(terminal2);
					int callIndexFromTerminal = methodCall.GetCallIndexFromTerminal(terminal2);
					Parameter item = new Parameter(db, terminal2.DataType, callIndexFromTerminal, terminal2.Direction == Direction.Input, terminal2.Direction == Direction.Output);
					list2.Add(item);
				}
			}
			list2.Sort(Parameter.ParameterComparer(orderByType));
			Generator.EmitMethodCall(viBuilder, list2);
			GenExHilight(methodCall, nodeBegin: false);
			viBuilder.RootClump.FireCount = 1;
			return;
		}
		throw new NotImplementedException("don't know how to call this function yet");
	}

	protected override void VisitWhileLoop(NationalInstruments.LabVIEW.DFIR.WhileLoop whileLoop)
	{
		VisitLoop(whileLoop);
	}

	protected override void VisitFrame(Frame frame)
	{
		GenExHilight(frame, nodeBegin: true);
		VisitStructure(frame);
		GenExHilight(frame, nodeBegin: false);
	}

	protected override void VisitStructure(Structure structure)
	{
		foreach (BorderNode item in structure.BorderNodes.Where((BorderNode node) => node.Direction == Direction.Input && !(node is NationalInstruments.LabVIEW.DFIR.LeftShiftRegister)))
		{
			item.AcceptVisitor(this);
		}
		foreach (Diagram diagram in structure.Diagrams)
		{
			diagram.AcceptVisitor(this);
		}
		foreach (BorderNode item2 in structure.BorderNodes.Where((BorderNode node) => node.Direction == Direction.Output && !(node is NationalInstruments.LabVIEW.DFIR.LoopCondition)))
		{
			item2.AcceptVisitor(this);
		}
	}

	protected override void VisitWire(Wire wire)
	{
		IEnumerable<Terminal> source = wire.Terminals.Where(Terminal.IsInput);
		Terminal terminal = source.First();
		if (terminal.ConnectedTerminal.ParentNode is NationalInstruments.LabVIEW.DFIR.LeftShiftRegister)
		{
			List<object> list = new List<object>();
			list.Add(TermData(terminal.ConnectedTerminal));
			list.Add(AllocMap.Find(terminal.ConnectedTerminal.ParentNode));
			Generator.Emit("Move", list, isVarArg: false);
		}
	}

	protected override void VisitLoopCondition(NationalInstruments.LabVIEW.DFIR.LoopCondition loopCondition)
	{
		Label label = Generator.DefineLabel();
		Labels.Push(label);
		if (loopCondition.Condition == LoopConditionType.StopIfTrue)
		{
			DataBuilder arg = AllocMap.Find(loopCondition.Terminals[0]);
			Generator.Emit("TestAndJump", label, ConditionCode.NotEqualTo, arg);
		}
		else
		{
			DataBuilder arg2 = AllocMap.Find(loopCondition.Terminals[0]);
			Generator.Emit("TestAndJump", label, ConditionCode.EqualTo, arg2);
		}
	}

	protected override void VisitLoopIndex(LoopIndex loopIndex)
	{
	}

	protected override void VisitLoopMax(LoopMax loopMax)
	{
	}

	protected override void VisitLeftShiftRegister(NationalInstruments.LabVIEW.DFIR.LeftShiftRegister leftShiftRegister)
	{
		if (leftShiftRegister.GetOuterTerminal(0).IsConnected)
		{
			List<object> list = new List<object>();
			list.Add(AllocMap.Find(leftShiftRegister));
			list.Add(TermData(leftShiftRegister.GetOuterTerminal(0)));
			Generator.Emit("Move", list, isVarArg: false);
		}
	}

	protected override void VisitRightShiftRegister(NationalInstruments.LabVIEW.DFIR.RightShiftRegister rightShiftRegister)
	{
		List<object> list = new List<object>();
		list.Add(AllocMap.Find(rightShiftRegister.AssociatedLeftShiftRegister));
		list.Add(AllocMap.Find(rightShiftRegister.Terminals[0]));
		Generator.Emit("Move", list, isVarArg: false);
	}

	protected override void VisitArrayIndexNode(ArrayIndexNode arrayIndexNode)
	{
		if (arrayIndexNode.NumberOfChunks > 1)
		{
			throw new NotImplementedException("Growing array index node unsupported.  Use multiple nodes instead");
		}
		List<object> list = new List<object>();
		list.Add(TermData(arrayIndexNode.GetElementTerminal(0)));
		list.Add(TermData(arrayIndexNode.ArrayInTerminal));
		list.Add(TermData(arrayIndexNode.GetIndexTerminal(0, 0)));
		Generator.Emit("ArrayIndex", list, isVarArg: false);
	}

	protected override void VisitArraySubsetNode(ArraySubsetNode arraySubsetNode)
	{
		List<object> list = new List<object>();
		list.Add(TermData(arraySubsetNode.ArrayOutTerminal));
		list.Add(TermData(arraySubsetNode.ArrayInTerminal));
		list.Add(TermData(arraySubsetNode.GetIndexTerminal(0)));
		list.Add(TermData(arraySubsetNode.GetLengthTerminal(0)));
		Generator.Emit("ArraySubset", list, isVarArg: false);
	}

	protected override void VisitDataAccessor(NationalInstruments.LabVIEW.DFIR.DataAccessor dataAccessor)
	{
		if (dataAccessor.Terminal.Direction == Direction.Input && dataAccessor.Terminal.IsConnected)
		{
			List<object> list = new List<object>();
			list.Add(AllocMap.Find(dataAccessor));
			list.Add(AllocMap.Find(dataAccessor.Terminal));
			Generator.Emit("Move", list, isVarArg: false);
		}
	}

	protected override void VisitConfigurableGlobal(ConfigurableGlobal configurableGlobal)
	{
		foreach (Terminal item in configurableGlobal.Terminals.Where((Terminal t) => t.Direction == Direction.Input))
		{
			List<object> list = new List<object>();
			list.Add(AllocMap.Find(configurableGlobal.Identifier + item.DataType.ToString()));
			list.Add(TermData(item));
			Generator.Emit("Move", list, isVarArg: false);
		}
		foreach (Terminal item2 in configurableGlobal.Terminals.Where((Terminal t) => t.Direction == Direction.Output))
		{
			List<object> list = new List<object>();
			list.Add(TermData(item2));
			list.Add(AllocMap.Find(configurableGlobal.Identifier + item2.DataType.ToString()));
			Generator.Emit("Move", list, isVarArg: false);
		}
	}
}

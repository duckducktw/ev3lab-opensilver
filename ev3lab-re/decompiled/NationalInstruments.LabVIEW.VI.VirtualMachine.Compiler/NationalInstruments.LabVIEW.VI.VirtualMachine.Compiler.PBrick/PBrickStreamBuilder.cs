using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.PBrick;

[SuppressMessage("Microsoft.Performance", "CA1814:PreferJaggedArraysOverMultidimensional", Justification = "this multidimensional array doesn't waste space")]
public class PBrickStreamBuilder
{
	private enum MoveInstructionTypes
	{
		Eight,
		Sixteen,
		ThirtyTwo,
		Float
	}

	private ModuleBuilder _module;

	private bool _uncertainOfSomeInstructionSizes;

	private List<Tuple<string, IDataType>> _mailboxNames;

	private Dictionary<ViBuilder, int> _viLocalByteCount;

	private static Dictionary<string, PBrickOpCode> _opCodeMisc;

	private static Dictionary<string, PBrickOpCode> _opCodeMap8;

	private static Dictionary<string, PBrickOpCode> _opCodeMap16;

	private static Dictionary<string, PBrickOpCode> _opCodeMap32;

	private static Dictionary<string, PBrickOpCode> _opCodeMapF;

	private static Dictionary<TypeCode, Dictionary<string, PBrickOpCode>> _mapMap;

	private static Dictionary<ConditionCode, string> _conditionCodeNameMap;

	[SuppressMessage("Microsoft.Performance", "CA1814:PreferJaggedArraysOverMultidimensional", Justification = "this multidimensional array doesn't waste space")]
	private static PBrickOpCode[,] _opCodeMapMoves;

	private static readonly Dictionary<TypeCode, MoveInstructionTypes> _clsTypeToMoveInstructionType;

	private static List<PBrickOpCode> _specialSizedInstructions;

	public PBrickStreamBuilder(ModuleBuilder model, List<Tuple<string, IDataType>> mailboxNames)
	{
		_module = model;
		_mailboxNames = mailboxNames;
		_viLocalByteCount = new Dictionary<ViBuilder, int>();
	}

	[SuppressMessage("Microsoft.Performance", "CA1814:PreferJaggedArraysOverMultidimensional", Justification = "thismultidimensionalarraydoesn'twastespace")]
	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static PBrickStreamBuilder()
	{
		_clsTypeToMoveInstructionType = new Dictionary<TypeCode, MoveInstructionTypes>
		{
			{
				TypeCode.Double,
				MoveInstructionTypes.Float
			},
			{
				TypeCode.Single,
				MoveInstructionTypes.Float
			},
			{
				TypeCode.Int16,
				MoveInstructionTypes.Sixteen
			},
			{
				TypeCode.UInt16,
				MoveInstructionTypes.Sixteen
			},
			{
				TypeCode.Int32,
				MoveInstructionTypes.ThirtyTwo
			},
			{
				TypeCode.UInt32,
				MoveInstructionTypes.ThirtyTwo
			},
			{
				TypeCode.SByte,
				MoveInstructionTypes.Eight
			},
			{
				TypeCode.Byte,
				MoveInstructionTypes.Eight
			},
			{
				TypeCode.Boolean,
				MoveInstructionTypes.Eight
			},
			{
				TypeCode.String,
				MoveInstructionTypes.Sixteen
			}
		};
		_opCodeMisc = new Dictionary<string, PBrickOpCode>();
		_opCodeMap8 = new Dictionary<string, PBrickOpCode>();
		_opCodeMap16 = new Dictionary<string, PBrickOpCode>();
		_opCodeMap32 = new Dictionary<string, PBrickOpCode>();
		_opCodeMapF = new Dictionary<string, PBrickOpCode>();
		_mapMap = new Dictionary<TypeCode, Dictionary<string, PBrickOpCode>>();
		_conditionCodeNameMap = new Dictionary<ConditionCode, string>();
		_opCodeMapMoves = new PBrickOpCode[4, 4];
		_opCodeMapMoves[0, 0] = PBrickOpCode.opMOVE88;
		_opCodeMapMoves[0, 1] = PBrickOpCode.opMOVE816;
		_opCodeMapMoves[0, 2] = PBrickOpCode.opMOVE832;
		_opCodeMapMoves[0, 3] = PBrickOpCode.opMOVE8F;
		_opCodeMapMoves[1, 0] = PBrickOpCode.opMOVE168;
		_opCodeMapMoves[1, 1] = PBrickOpCode.opMOVE1616;
		_opCodeMapMoves[1, 2] = PBrickOpCode.opMOVE1632;
		_opCodeMapMoves[1, 3] = PBrickOpCode.opMOVE16F;
		_opCodeMapMoves[2, 0] = PBrickOpCode.opMOVE328;
		_opCodeMapMoves[2, 1] = PBrickOpCode.opMOVE3216;
		_opCodeMapMoves[2, 2] = PBrickOpCode.opMOVE3232;
		_opCodeMapMoves[2, 3] = PBrickOpCode.opMOVE32F;
		_opCodeMapMoves[3, 0] = PBrickOpCode.opMOVEF8;
		_opCodeMapMoves[3, 1] = PBrickOpCode.opMOVEF16;
		_opCodeMapMoves[3, 2] = PBrickOpCode.opMOVEF32;
		_opCodeMapMoves[3, 3] = PBrickOpCode.opMOVEFF;
		_specialSizedInstructions = new List<PBrickOpCode>();
		_mapMap.Add(TypeCode.Byte, _opCodeMap8);
		_mapMap.Add(TypeCode.SByte, _opCodeMap8);
		_mapMap.Add(TypeCode.Boolean, _opCodeMap8);
		_mapMap.Add(TypeCode.Int16, _opCodeMap16);
		_mapMap.Add(TypeCode.UInt16, _opCodeMap16);
		_mapMap.Add(TypeCode.Int32, _opCodeMap32);
		_mapMap.Add(TypeCode.UInt32, _opCodeMap32);
		_mapMap.Add(TypeCode.Single, _opCodeMapF);
		_mapMap.Add(TypeCode.Double, _opCodeMapF);
		_opCodeMap8.Add("Add", PBrickOpCode.opADD8);
		_opCodeMap16.Add("Add", PBrickOpCode.opADD16);
		_opCodeMap32.Add("Add", PBrickOpCode.opADD32);
		_opCodeMapF.Add("Add", PBrickOpCode.opADDF);
		_opCodeMap8.Add("Multiply", PBrickOpCode.opMUL8);
		_opCodeMap16.Add("Multiply", PBrickOpCode.opMUL16);
		_opCodeMap32.Add("Multiply", PBrickOpCode.opMUL32);
		_opCodeMapF.Add("Multiply", PBrickOpCode.opMULF);
		_opCodeMap8.Add("Subtract", PBrickOpCode.opSUB8);
		_opCodeMap16.Add("Subtract", PBrickOpCode.opSUB16);
		_opCodeMap32.Add("Subtract", PBrickOpCode.opSUB32);
		_opCodeMapF.Add("Subtract", PBrickOpCode.opSUBF);
		_opCodeMap8.Add("Divide", PBrickOpCode.opDIV8);
		_opCodeMap16.Add("Divide", PBrickOpCode.opDIV16);
		_opCodeMap32.Add("Divide", PBrickOpCode.opDIV32);
		_opCodeMapF.Add("Divide", PBrickOpCode.opDIVF);
		_opCodeMap8.Add("Modulo", PBrickOpCode.opMathMod8);
		_opCodeMap16.Add("Modulo", PBrickOpCode.opMathMod16);
		_opCodeMap32.Add("Modulo", PBrickOpCode.opMathMod32);
		_opCodeMapF.Add("Modulo", PBrickOpCode.opMathModulo);
		_opCodeMapF.Add("AbsoluteValue", PBrickOpCode.opMathAbsoluteValue);
		_opCodeMapF.Add("Sqrt", PBrickOpCode.opMathSquareRoot);
		_opCodeMapF.Add("Exponent", PBrickOpCode.opMathPower);
		_opCodeMapF.Add("Round", PBrickOpCode.opMathRound);
		_opCodeMapF.Add("RoundDown", PBrickOpCode.opMathFloor);
		_opCodeMapF.Add("RoundUp", PBrickOpCode.opMathCeiling);
		_opCodeMap8.Add("Or", PBrickOpCode.opOR8);
		_opCodeMap16.Add("Or", PBrickOpCode.opOR16);
		_opCodeMap32.Add("Or", PBrickOpCode.opOR32);
		_opCodeMap8.Add("Xor", PBrickOpCode.opXOR8);
		_opCodeMap16.Add("Xor", PBrickOpCode.opXOR16);
		_opCodeMap32.Add("Xor", PBrickOpCode.opXOR32);
		_opCodeMap8.Add("And", PBrickOpCode.opAND8);
		_opCodeMap16.Add("And", PBrickOpCode.opAND16);
		_opCodeMap32.Add("And", PBrickOpCode.opAND32);
		_opCodeMap8.Add("Not", PBrickOpCode.opXOR8);
		_opCodeMap8.Add("TestAndJump", PBrickOpCode.opJRTRUE);
		_opCodeMap32.Add("TestAndJump", PBrickOpCode.opJRTRUE);
		_opCodeMap8.Add("CompareAndJump", PBrickOpCode.opJREQ8);
		_opCodeMap16.Add("CompareAndJump", PBrickOpCode.opJREQ16);
		_opCodeMap32.Add("CompareAndJump", PBrickOpCode.opJREQ32);
		_opCodeMapF.Add("CompareAndJump", PBrickOpCode.opJREQF);
		_opCodeMap8.Add("EqualTo", PBrickOpCode.opCPEQ8);
		_opCodeMap16.Add("EqualTo", PBrickOpCode.opCPEQ16);
		_opCodeMap32.Add("EqualTo", PBrickOpCode.opCPEQ32);
		_opCodeMapF.Add("EqualTo", PBrickOpCode.opCPEQF);
		_opCodeMap8.Add("GreaterThan", PBrickOpCode.opCPGT8);
		_opCodeMap16.Add("GreaterThan", PBrickOpCode.opCPGT16);
		_opCodeMap32.Add("GreaterThan", PBrickOpCode.opCPGT32);
		_opCodeMapF.Add("GreaterThan", PBrickOpCode.opCPGTF);
		_opCodeMap8.Add("GreaterThanOrEqualTo", PBrickOpCode.opCPGTEQ8);
		_opCodeMap16.Add("GreaterThanOrEqualTo", PBrickOpCode.opCPGTEQ16);
		_opCodeMap32.Add("GreaterThanOrEqualTo", PBrickOpCode.opCPGTEQ32);
		_opCodeMapF.Add("GreaterThanOrEqualTo", PBrickOpCode.opCPGTEQF);
		_opCodeMap8.Add("LessThan", PBrickOpCode.opCPLT8);
		_opCodeMap16.Add("LessThan", PBrickOpCode.opCPLT16);
		_opCodeMap32.Add("LessThan", PBrickOpCode.opCPLT32);
		_opCodeMapF.Add("LessThan", PBrickOpCode.opCPLTF);
		_opCodeMap8.Add("LessThanOrEqualTo", PBrickOpCode.opCPLTEQ8);
		_opCodeMap16.Add("LessThanOrEqualTo", PBrickOpCode.opCPLTEQ16);
		_opCodeMap32.Add("LessThanOrEqualTo", PBrickOpCode.opCPLTEQ32);
		_opCodeMapF.Add("LessThanOrEqualTo", PBrickOpCode.opCPLTEQF);
		_opCodeMap8.Add("NotEqualTo", PBrickOpCode.opCPNEQ8);
		_opCodeMap16.Add("NotEqualTo", PBrickOpCode.opCPNEQ16);
		_opCodeMap32.Add("NotEqualTo", PBrickOpCode.opCPNEQ32);
		_opCodeMapF.Add("NotEqualTo", PBrickOpCode.opCPNEQF);
		_opCodeMisc.Add("CodeEnd", PBrickOpCode.opOBJECTEND);
		_opCodeMisc.Add("Return", PBrickOpCode.opRETURN);
		_opCodeMisc.Add("Call", PBrickOpCode.opCALL);
		_opCodeMisc.Add("Jump", PBrickOpCode.opJR);
		_opCodeMisc.Add("PbrInputRead", PBrickOpCode.opINPUTREAD);
		_opCodeMisc.Add("PbrUIWrite", PBrickOpCode.opUIWRITE);
		_opCodeMisc.Add("PbrUIFlush", PBrickOpCode.opUIFLUSH);
		_opCodeMisc.Add("PbrOutput_Power", PBrickOpCode.opOUTPUTPOWER);
		_opCodeMisc.Add("PbrTimerWait", PBrickOpCode.opTIMERWAIT);
		_opCodeMisc.Add("PbrTimerReady", PBrickOpCode.opTIMERREADY);
		_opCodeMisc.Add("Sine", PBrickOpCode.opMathSin);
		_opCodeMisc.Add("Cosine", PBrickOpCode.opMathCos);
		_opCodeMisc.Add("Tangent", PBrickOpCode.opMathTan);
		_opCodeMisc.Add("InverseSine", PBrickOpCode.opMathASin);
		_opCodeMisc.Add("InverseCosine", PBrickOpCode.opMathACos);
		_opCodeMisc.Add("InverseTangent", PBrickOpCode.opMathATan);
		_opCodeMisc.Add("Ln", PBrickOpCode.opMathLn);
		_opCodeMisc.Add("Log", PBrickOpCode.opMathLog);
		_opCodeMisc.Add("StringConcatenate", PBrickOpCode.opSTRING);
		_opCodeMisc.Add("ToString", PBrickOpCode.opStringValueToString);
		_opCodeMisc.Add("ArrayInsertElement", PBrickOpCode.opARRAYWRITE);
		_opCodeMisc.Add("ArrayBuild", PBrickOpCode.opArrayAppend);
		_opCodeMisc.Add("ArrayIndex", PBrickOpCode.opARRAYREAD);
		_opCodeMisc.Add("ArraySize", PBrickOpCode.opArraySize);
		_opCodeMisc.Add("ObjectTrigger", PBrickOpCode.opOBJECTTRIG);
		_opCodeMisc.Add("ObjectWait", PBrickOpCode.opOBJECTWAIT);
		_conditionCodeNameMap.Add(ConditionCode.EqualTo, "EqualTo");
		_conditionCodeNameMap.Add(ConditionCode.GreaterThan, "GreaterThan");
		_conditionCodeNameMap.Add(ConditionCode.GreaterThanOrEqualTo, "GreaterThanOrEqualTo");
		_conditionCodeNameMap.Add(ConditionCode.LessThan, "LessThan");
		_conditionCodeNameMap.Add(ConditionCode.LessThanOrEqualTo, "LessThanOrEqualTo");
		_conditionCodeNameMap.Add(ConditionCode.NotEqualTo, "NotEqualTo");
		_specialSizedInstructions.Add(PBrickOpCode.opOBJECTEND);
		_specialSizedInstructions.Add(PBrickOpCode.opRETURN);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public PBrickOpCode NamedOpToOpCode(Instruction instruction)
	{
		if (instruction is PBRDirectCodeInstruction)
		{
			return (instruction as PBRDirectCodeInstruction).OpCode;
		}
		if (_opCodeMisc.TryGetValue(instruction.OpName, out var value))
		{
			return value;
		}
		string text;
		DataBuilder dataBuilder;
		if (instruction is ConditionalBranchInstruction)
		{
			ConditionalBranchInstruction conditionalBranchInstruction = instruction as ConditionalBranchInstruction;
			text = instruction.OpName;
			dataBuilder = conditionalBranchInstruction.CompareOperand1;
			if (text == "TestAndJump")
			{
				if (conditionalBranchInstruction.ConditionCode == ConditionCode.NotEqualTo)
				{
					return PBrickOpCode.opJRTRUE;
				}
				return PBrickOpCode.opJRFALSE;
			}
		}
		else if (instruction is CompareInstruction)
		{
			CompareInstruction compareInstruction = instruction as CompareInstruction;
			text = _conditionCodeNameMap[compareInstruction.ConditionCode];
			dataBuilder = compareInstruction.Operand2;
		}
		else
		{
			if (instruction.OpName == "Move")
			{
				object[] args = instruction.GetArgs();
				if (((DataBuilder)args[0]).IsArray)
				{
					return PBrickOpCode.opArrayCopy;
				}
				TypeCode typeCode = ((DataBuilder)args[1]).BuilderType.TypeCode;
				MoveInstructionTypes moveInstructionTypes = _clsTypeToMoveInstructionType[typeCode];
				typeCode = ((DataBuilder)args[0]).BuilderType.TypeCode;
				MoveInstructionTypes moveInstructionTypes2 = _clsTypeToMoveInstructionType[typeCode];
				return _opCodeMapMoves[(int)moveInstructionTypes, (int)moveInstructionTypes2];
			}
			text = instruction.OpName;
			dataBuilder = (DataBuilder)instruction.GetArgs()[0];
			LogicException.Assert(dataBuilder.BuilderType == ((DataBuilder)instruction.GetArgs()[1]).BuilderType, "No Polymorphism for you!");
		}
		IDataType builderType = dataBuilder.BuilderType;
		Dictionary<string, PBrickOpCode> dictionary = _mapMap[builderType.TypeCode];
		return dictionary[text];
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public byte[] GenerateBytes()
	{
		int num = 0;
		_uncertainOfSomeInstructionSizes = true;
		List<Instruction> list = new List<Instruction>();
		List<Instruction> list2 = new List<Instruction>();
		foreach (ViBuilder value in _module.ViBuilders.Values)
		{
			Dictionary<int, ClumpBuilder> clumps = (from pair in value.Clumps
				group pair by pair.Value into @group
				select @group.First()).ToDictionary((KeyValuePair<int, ClumpBuilder> pair) => pair.Key, (KeyValuePair<int, ClumpBuilder> pair) => pair.Value);
			value.Clumps = clumps;
			if (value.IsReentrant)
			{
				num += value.ReentrantCallerAdditionalHeaderCount;
			}
			num += value.Clumps.Count;
		}
		List<object> list3 = new List<object>();
		list3.Add(0);
		list3.Add(15);
		PBRDirectCodeInstruction item = new PBRDirectCodeInstruction(PBrickOpCode.opOUTPUTRESET, list3);
		list.Add(item);
		list3 = new List<object>();
		list3.Add(-1);
		PBRDirectCodeInstruction item2 = new PBRDirectCodeInstruction(PBrickOpCode.opInputDeviceClrAll, list3);
		list.Add(item2);
		int num2 = 0;
		foreach (Tuple<string, IDataType> mailboxName in _mailboxNames)
		{
			list3 = new List<object>();
			DataBuilder item3 = _module.DefineConstant(BuiltinDataType.Byte, num2);
			list3.Add(item3);
			DataBuilder item4 = _module.DefineGlobal(BuiltinDataType.String, mailboxName.Item1);
			list3.Add(item4);
			int num3 = 0;
			if (mailboxName.Item2 == BuiltinDataType.Single)
			{
				num3 = 3;
			}
			else if (mailboxName.Item2 == BuiltinDataType.String)
			{
				num3 = 4;
			}
			DataBuilder item5 = _module.DefineConstant(BuiltinDataType.Byte, num3);
			list3.Add(item5);
			DataBuilder item6 = _module.DefineConstant(BuiltinDataType.Byte, 1.0);
			list3.Add(item6);
			DataBuilder item7 = _module.DefineConstant(BuiltinDataType.Byte, 1.0);
			list3.Add(item7);
			PBRDirectCodeInstruction item8 = new PBRDirectCodeInstruction(PBrickOpCode.opMailboxOpen, list3);
			list2.Add(item8);
			num2++;
		}
		int num4 = 0;
		_module.Globals.Sort(DataBuilderExtensions.PBRDataBuilderComparer());
		foreach (DataBuilder global in _module.Globals)
		{
			if ((object)global.BuilderType.CompiledType == typeof(RXEMutex))
			{
				continue;
			}
			if (global.BuilderType.TypeCode == TypeCode.Double)
			{
				throw new NotSupportedException("PBrick does not support 64 bit floating point numbers.");
			}
			if (global.Value == null)
			{
				global.SetTargetOffset(num4, 0);
				num4 += global.GetPBRStaticSizeInRam(num4);
			}
			if (global.BuilderType.Equals(BuiltinDataType.String))
			{
				global.SetTargetOffset(num4, 0);
				num4 += 2;
				List<object> list4 = new List<object>();
				int num5 = 1;
				if (global.Value != null)
				{
					num5 = ((string)global.Value).Length;
				}
				list4.Add((byte)1);
				list4.Add(num5);
				list4.Add(global);
				PBRDirectCodeInstruction item9 = new PBRDirectCodeInstruction(PBrickOpCode.opARRAY, list4);
				list.Add(item9);
				if (global.Value != null)
				{
					list4 = new List<object>();
					list4.Add((byte)5);
					list4.Add(global.Value);
					list4.Add(global);
					item9 = new PBRDirectCodeInstruction(PBrickOpCode.opSTRING, list4);
					list.Add(item9);
				}
			}
			else if (global.IsArray)
			{
				global.SetTargetOffset(num4, 0);
				num4 += 2;
				List<object> list5 = new List<object>();
				ArrayCommand arrayCommand = ArrayCreateCommandFromType(global.BuilderType);
				list5.Add((byte)arrayCommand);
				if (!(global.Value is Array))
				{
					list5.Add(0);
					list5.Add(global);
					PBRDirectCodeInstruction item10 = new PBRDirectCodeInstruction(PBrickOpCode.opARRAY, list5);
					list.Add(item10);
					continue;
				}
				list5.Add((global.Value as Array).Length);
				list5.Add(global);
				PBRDirectCodeInstruction item11 = new PBRDirectCodeInstruction(PBrickOpCode.opARRAY, list5);
				list.Add(item11);
				list5 = new List<object>();
				arrayCommand = ArrayInitCommandFromType(global.BuilderType);
				list5.Add((byte)arrayCommand);
				list5.Add(global);
				list5.Add(0);
				list5.Add((global.Value as Array).Length);
				list5.Add(global.Value);
				item11 = new PBRDirectCodeInstruction(PBrickOpCode.opARRAY, list5);
				list.Add(item11);
			}
			else if (global.Value != null)
			{
				if (global.StorageClass != StorageClass.Constant && (object)global.BuilderType.CompiledType != typeof(RXEMutex))
				{
					throw new InvalidStateException("Invalid PBR global");
				}
				global.SetTargetOffset(-1, 0);
			}
		}
		list = list.Concat(list2).ToList();
		ByteCodeGenerator codeGenerator = _module.ViBuilders.Values.First().Clumps.Values.First().CodeGenerator;
		foreach (Label label in codeGenerator.Labels)
		{
			label.TargetInstructionIndex += list.Count;
		}
		codeGenerator.Instructions = list.Concat(codeGenerator.Instructions).ToList();
		foreach (ViBuilder value2 in _module.ViBuilders.Values)
		{
			list = new List<Instruction>();
			List<Instruction> list6 = new List<Instruction>();
			foreach (DataBuilder nonParameterLocal in value2.GetNonParameterLocals())
			{
				if (nonParameterLocal.IsArray)
				{
					List<object> list7 = new List<object>();
					if (nonParameterLocal.BuilderType.Equals(BuiltinDataType.String))
					{
						list7.Add((byte)1);
					}
					else
					{
						ArrayCommand arrayCommand2 = ArrayCreateCommandFromType(nonParameterLocal.BuilderType);
						list7.Add((byte)arrayCommand2);
					}
					list7.Add(1);
					list7.Add(nonParameterLocal);
					PBRDirectCodeInstruction item12 = new PBRDirectCodeInstruction(PBrickOpCode.opARRAY, list7);
					list.Add(item12);
					list7 = new List<object>();
					list7.Add(nonParameterLocal);
					item12 = new PBRDirectCodeInstruction(PBrickOpCode.opArrayDelete, list7);
					list6.Add(item12);
				}
			}
			foreach (Label label2 in value2.RootClump.CodeGenerator.Labels)
			{
				label2.TargetInstructionIndex += list.Count;
			}
			value2.RootClump.CodeGenerator.Instructions = list.Concat(value2.RootClump.CodeGenerator.Instructions).ToList();
			List<Instruction> instructions = value2.RootClump.CodeGenerator.Instructions;
			int index = instructions.Count - 1;
			instructions.InsertRange(index, list6);
		}
		CalculateLocalOffests();
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		int num6 = 0;
		while (_uncertainOfSomeInstructionSizes)
		{
			_uncertainOfSomeInstructionSizes = false;
			num6 = (int)binaryWriter.BaseStream.Position;
			if (num6 <= 0)
			{
				_uncertainOfSomeInstructionSizes = true;
			}
			memoryStream = new MemoryStream();
			binaryWriter = new BinaryWriter(memoryStream);
			WriteImageHeader(binaryWriter, num, num4, num6);
			WriteObjectHeaders(binaryWriter);
			WriteCodeSection(binaryWriter);
		}
		binaryWriter.Seek(0, SeekOrigin.Begin);
		return memoryStream.ToArray();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private ArrayCommand ArrayInitCommandFromType(IDataType dataType)
	{
		if (dataType == BuiltinDataType.ByteArray1D || dataType == BuiltinDataType.SByteArray1D || dataType == BuiltinDataType.BooleanArray1D)
		{
			return ArrayCommand.Init8;
		}
		if (dataType == BuiltinDataType.Int16Array1D || dataType == BuiltinDataType.UInt16Array1D)
		{
			return ArrayCommand.Init16;
		}
		if (dataType == BuiltinDataType.Int32Array1D || dataType == BuiltinDataType.UInt32Array1D)
		{
			return ArrayCommand.Init32;
		}
		if (dataType == BuiltinDataType.SingleArray1D)
		{
			return ArrayCommand.InitF;
		}
		throw new NotImplementedException("Unsupported array type: " + dataType);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private ArrayCommand ArrayCreateCommandFromType(IDataType dataType)
	{
		if (dataType == BuiltinDataType.ByteArray1D || dataType == BuiltinDataType.SByteArray1D || dataType == BuiltinDataType.BooleanArray1D)
		{
			return ArrayCommand.Create8;
		}
		if (dataType == BuiltinDataType.Int16Array1D || dataType == BuiltinDataType.UInt16Array1D)
		{
			return ArrayCommand.Create16;
		}
		if (dataType == BuiltinDataType.Int32Array1D || dataType == BuiltinDataType.UInt32Array1D)
		{
			return ArrayCommand.Create32;
		}
		if (dataType == BuiltinDataType.SingleArray1D)
		{
			return ArrayCommand.CreateF;
		}
		throw new NotImplementedException("Unsupported array type: " + dataType);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void WriteImageHeader(BinaryWriter stream, int totalClumps, int totalBytes, int fileSize)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes("LEGO");
		stream.Write(bytes, 0, 4);
		stream.Write(fileSize);
		stream.Write((short)57);
		stream.Write((short)totalClumps);
		stream.Write(totalBytes);
	}

	private void CalculateLocalOffests()
	{
		int num = 1;
		foreach (ViBuilder value in _module.ViBuilders.Values)
		{
			value.Locals.Sort(DataBuilderExtensions.PBRDataBuilderComparer());
			List<DataBuilder> locals = value.Locals;
			value.Locals = new List<DataBuilder>();
			value.Parameters.Sort(Parameter.ParameterComparer(compareByType: true));
			foreach (Parameter parameter in value.Parameters)
			{
				value.Locals.Add(parameter.DataBuilder);
				locals.Remove(parameter.DataBuilder);
			}
			value.Locals.AddRange(locals);
			int num2 = 0;
			foreach (DataBuilder local in value.Locals)
			{
				LogicException.Assert(local.BuilderType.TypeCode != TypeCode.Double, "Doubles should have been removed at the DefineLocal level.  Something went wrong to arrive here");
				int pBRStaticSizeInRam = local.GetPBRStaticSizeInRam(num2);
				num2 = ((num2 % pBRStaticSizeInRam == 0) ? num2 : (num2 + (pBRStaticSizeInRam - num2 % pBRStaticSizeInRam)));
				local.SetTargetOffset(num2, num);
				num2 += local.GetPBRStaticSizeInRam(num2);
			}
			num++;
			_viLocalByteCount.Add(value, num2);
		}
	}

	private void WriteObjectHeaders(BinaryWriter stream)
	{
		int num = 1;
		foreach (ViBuilder value in _module.ViBuilders.Values)
		{
			int localBytes = _viLocalByteCount[value];
			foreach (ClumpBuilder value2 in value.Clumps.Values)
			{
				WriteObjectHeader(stream, value, localBytes, value2);
				value2.Index = num;
				if (value2 == value.RootClump && value.IsReentrant)
				{
					for (int i = 0; i < value.ReentrantCallerAdditionalHeaderCount; i++)
					{
						WriteObjectHeader(stream, value, localBytes, value2);
						num++;
					}
				}
				num++;
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool DoesInstructionUseHandleEncoding(Instruction instruction)
	{
		if (!(instruction is PBRDirectCodeInstruction { OpCode: var opCode }))
		{
			switch (instruction.OpName)
			{
			case "PbrUIWrite":
			case "ToString":
				return true;
			default:
				return false;
			}
		}
		switch (opCode)
		{
		case PBrickOpCode.opNoteToFrequency:
		case PBrickOpCode.opSTRING:
		case PBrickOpCode.opUIDRAW:
		case PBrickOpCode.opInputSample:
		case PBrickOpCode.opINPUTWRITE:
		case PBrickOpCode.opComTest:
		case PBrickOpCode.opMailboxOpen:
		case PBrickOpCode.opMailboxWrite:
		case PBrickOpCode.opMailboxRead:
		case PBrickOpCode.opStringGetSize:
		case PBrickOpCode.opStringConcat:
		case PBrickOpCode.opStringValueToString:
		case PBrickOpCode.opUIDrawBmpFile:
		case PBrickOpCode.opSoundPlayFile:
		case PBrickOpCode.opSoundRepeat:
		case PBrickOpCode.opInputDeviceSetup:
		case PBrickOpCode.opInputDeviceGetName:
		case PBrickOpCode.opInputDeviceGetModeName:
		case PBrickOpCode.opFileOpenAppend:
		case PBrickOpCode.opFileOpenRead:
		case PBrickOpCode.opFileOpenWrite:
		case PBrickOpCode.opFileReadText:
		case PBrickOpCode.opFileWriteText:
		case PBrickOpCode.opFileGetHandle:
		case PBrickOpCode.opFileCloseLog:
		case PBrickOpCode.opFileOpenLog:
		case PBrickOpCode.opFileRemove:
		case PBrickOpCode.opFileNameExist:
		case PBrickOpCode.opComSetConnection:
			return true;
		case PBrickOpCode.opFILE:
			throw new NotSupportedException("Do not use opFILE.  Use the specific command");
		default:
			return false;
		}
	}

	private static void WriteObjectHeader(BinaryWriter stream, ViBuilder viBuilder, int localBytes, ClumpBuilder clump)
	{
		Instruction instruction = clump.CodeGenerator.Instructions[0];
		int value = ((viBuilder.IsSubVI && clump == viBuilder.RootClump) ? (instruction.TargetAddress - (1 + viBuilder.Parameters.Count)) : instruction.TargetAddress);
		stream.Write(value);
		stream.Write((ushort)((clump != viBuilder.RootClump) ? ((uint)viBuilder.RootClump.Index) : 0u));
		stream.Write(clump.FireCount);
		stream.Write(localBytes);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "totalCodeSize", Justification = "TODO")]
	private void WriteCodeSection(BinaryWriter stream)
	{
		foreach (ViBuilder value in _module.ViBuilders.Values)
		{
			if (value.IsSubVI)
			{
				WriteSubCallParamHeaderInfo(stream, value);
			}
			foreach (KeyValuePair<int, ClumpBuilder> clump in value.Clumps)
			{
				foreach (Instruction instruction in clump.Value.CodeGenerator.Instructions)
				{
					if (instruction.TargetAddress < 0)
					{
						instruction.TargetAddress = (int)stream.BaseStream.Position;
					}
					else if (instruction.TargetAddress != (int)stream.BaseStream.Position)
					{
						_uncertainOfSomeInstructionSizes = true;
						instruction.TargetAddress = (int)stream.BaseStream.Position;
					}
					if (instruction is ConditionalBranchInstruction)
					{
						WriteConditionalBranchInstruction(stream, instruction as ConditionalBranchInstruction);
					}
					else if (instruction is BranchInstruction)
					{
						WriteBranchInstruction(stream, instruction as BranchInstruction);
					}
					else if (instruction is CompareInstruction)
					{
						WriteCompareInstruction(stream, instruction as CompareInstruction);
					}
					else if (instruction is CodeEndInstruction)
					{
						WriteCodeEndInstruction(stream, instruction as CodeEndInstruction);
					}
					else if (instruction is CallInstruction)
					{
						WriteCallInstruction(stream, instruction as CallInstruction);
					}
					else if (instruction is ClumpInstruction)
					{
						WriteClumpInstruction(stream, instruction as ClumpInstruction);
					}
					else if (instruction is PBRDirectCodeInstruction)
					{
						WritePBRDirectCodeInstruction(stream, instruction as PBRDirectCodeInstruction);
					}
					else
					{
						WriteInstruction(stream, instruction);
					}
				}
			}
		}
	}

	private void WritePBRDirectCodeInstruction(BinaryWriter stream, PBRDirectCodeInstruction instruction)
	{
		object[] args = instruction.GetArgs();
		stream.WriteOpCode(instruction.OpCode);
		if (instruction.OpCode == PBrickOpCode.opFileWriteLog)
		{
			for (int i = 0; i < 4; i++)
			{
				WriteArgument(stream, args[i], i == 3);
			}
			return;
		}
		object[] array = args;
		foreach (object argument in array)
		{
			WriteArgument(stream, argument, DoesInstructionUseHandleEncoding(instruction));
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void WriteSubCallParamHeaderInfo(BinaryWriter stream, ViBuilder viBuilder)
	{
		stream.Write((byte)viBuilder.Parameters.Count);
		foreach (Parameter parameter in viBuilder.Parameters)
		{
			byte b = 0;
			if (parameter.IsInput || parameter.DataBuilder.IsArray)
			{
				b = 128;
			}
			if (parameter.IsOutput)
			{
				b |= 0x40;
			}
			switch (parameter.DataBuilder.GetPBRStaticSizeInRam(0))
			{
			case 2:
				b |= 1;
				break;
			case 4:
				b |= 2;
				break;
			}
			if (parameter.DataBuilder.BuilderType.TypeCode == TypeCode.Single)
			{
				b |= 1;
			}
			stream.Write(b);
		}
	}

	private void WriteClumpInstruction(BinaryWriter stream, ClumpInstruction clumpInstruction)
	{
		PBrickOpCode opCode = NamedOpToOpCode(clumpInstruction);
		stream.WriteOpCode(opCode);
		WriteArgument(stream, clumpInstruction.Clump.Index, DoesInstructionUseHandleEncoding(clumpInstruction));
	}

	private void WriteCodeEndInstruction(BinaryWriter stream, CodeEndInstruction codeEndInstruction)
	{
		PBrickOpCode pBrickOpCode = NamedOpToOpCode(codeEndInstruction);
		stream.WriteOpCode(pBrickOpCode);
		if (pBrickOpCode == PBrickOpCode.opRETURN)
		{
			stream.Write((byte)10);
		}
	}

	private void WriteInstruction(BinaryWriter stream, Instruction instruction)
	{
		PBrickOpCode pBrickOpCode = NamedOpToOpCode(instruction);
		List<object> list = instruction.GetArgs().ToList();
		object item = list.ElementAt(0);
		list.RemoveAt(0);
		list.Add(item);
		stream.WriteOpCode(pBrickOpCode);
		if (pBrickOpCode == PBrickOpCode.opRETURN)
		{
			return;
		}
		foreach (object item2 in list)
		{
			WriteArgument(stream, item2, DoesInstructionUseHandleEncoding(instruction));
		}
	}

	private void WriteCompareInstruction(BinaryWriter stream, CompareInstruction instruction)
	{
		List<object> list = new List<object>();
		PBrickOpCode opCode = NamedOpToOpCode(instruction);
		object[] args = instruction.GetArgs();
		foreach (object obj in args)
		{
			if (obj is DataBuilder)
			{
				list.Add(obj);
			}
		}
		stream.WriteOpCode(opCode);
		if (list.Count == 3)
		{
			object value = list[1];
			list[1] = list[2];
			list[2] = value;
		}
		list.Reverse();
		foreach (object item in list)
		{
			WriteArgument(stream, item, DoesInstructionUseHandleEncoding(instruction));
		}
	}

	private void WriteBranchInstruction(BinaryWriter stream, BranchInstruction instruction)
	{
		PBrickOpCode opCode = NamedOpToOpCode(instruction);
		stream.WriteOpCode(opCode);
		WriteArgument(stream, instruction.Label, DoesInstructionUseHandleEncoding(instruction));
	}

	private void WriteConditionalBranchInstruction(BinaryWriter stream, ConditionalBranchInstruction instruction)
	{
		PBrickOpCode opCode = NamedOpToOpCode(instruction);
		stream.WriteOpCode(opCode);
		WriteArgument(stream, instruction.CompareOperand1, DoesInstructionUseHandleEncoding(instruction));
		if (instruction.CompareOperand2 != null)
		{
			WriteArgument(stream, instruction.CompareOperand2, DoesInstructionUseHandleEncoding(instruction));
		}
		WriteArgument(stream, instruction.Label, DoesInstructionUseHandleEncoding(instruction));
	}

	private void WriteCallInstruction(BinaryWriter stream, CallInstruction instruction)
	{
		PBrickOpCode opCode = NamedOpToOpCode(instruction);
		stream.WriteOpCode(opCode);
		WriteArgument(stream, (short)instruction.VI.RootClump.Index + instruction.ReentrantIndex, DoesInstructionUseHandleEncoding(instruction));
		stream.Write((byte)instruction.Arguments.Count);
		List<Parameter> parameters = instruction.VI.Parameters;
		IEnumerator<Parameter> DestParamIter = parameters.GetEnumerator();
		while (DestParamIter.MoveNext())
		{
			Parameter parameter = instruction.Arguments.Where((Parameter p) => p.ConnectorIndex == DestParamIter.Current.ConnectorIndex && p.IsInput == DestParamIter.Current.IsInput).Single();
			if (parameter.DataBuilder != null)
			{
				WriteArgument(stream, parameter.DataBuilder, DoesInstructionUseHandleEncoding(instruction));
				continue;
			}
			if (DestParamIter.Current.DataBuilder.Value == null)
			{
				if (DestParamIter.Current.DBType.TypeCode == TypeCode.String)
				{
					throw new NotImplementedException("Unwired string inputs with no default value are not currently supported.");
				}
				WriteArgument(stream, 0, instructionUsesHandleEncoding: false);
			}
			WriteArgument(stream, DestParamIter.Current.DataBuilder.Value, DoesInstructionUseHandleEncoding(instruction));
		}
	}

	private void WriteDataBuilderArgument(BinaryWriter stream, DataBuilder db, bool instructionUsesHandleEncoding)
	{
		if (db.StorageClass == StorageClass.Constant)
		{
			if (db.Value is float || db.Value is float)
			{
				stream.WriteFloatArgument(Convert.ToSingle(db.Value, CultureInfo.InvariantCulture));
			}
			else
			{
				stream.WriteIntArgument(db.IntValue, ArgType.Integer, isHandle: false);
			}
		}
		else
		{
			stream.WriteIntArgument(db.TargetOffset, _module.Globals.Contains(db) ? ArgType.GlobalOffset : ArgType.LocalOffset, db.IsArray && instructionUsesHandleEncoding);
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void WriteArgument(BinaryWriter stream, object argument, bool instructionUsesHandleEncoding)
	{
		if (argument is DataBuilder)
		{
			WriteDataBuilderArgument(stream, argument as DataBuilder, instructionUsesHandleEncoding);
		}
		else if (argument is Label)
		{
			WritelabelArgument(stream, argument as Label);
		}
		else if (argument is ushort || argument is int || argument is short || argument is byte || argument is sbyte)
		{
			int argument2 = Convert.ToInt32(argument, CultureInfo.InvariantCulture);
			stream.WriteIntArgument(argument2, ArgType.Integer, isHandle: false);
		}
		else
		{
			if (argument == null)
			{
				return;
			}
			if (argument is float)
			{
				stream.WriteFloatArgument(Convert.ToSingle(argument, CultureInfo.InvariantCulture));
			}
			else if (argument is string)
			{
				stream.WriteStringArgument(argument as string);
			}
			else if (argument is Array)
			{
				if (argument is bool[])
				{
					bool[] array = argument as bool[];
					foreach (bool flag in array)
					{
						stream.WriteIntArgument(flag ? 1 : 0, ArgType.Integer);
					}
				}
				if (argument is byte[] || argument is sbyte[])
				{
					byte[] array2 = argument as byte[];
					foreach (byte argument3 in array2)
					{
						stream.WriteIntArgument(argument3, ArgType.Integer);
					}
				}
				else if (argument is short[] || argument is ushort[])
				{
					short[] array3 = argument as short[];
					foreach (short argument4 in array3)
					{
						stream.WriteIntArgument(argument4, ArgType.Integer);
					}
				}
				else if (argument is int[] || argument is uint[])
				{
					int[] array4 = argument as int[];
					foreach (int argument5 in array4)
					{
						stream.WriteIntArgument(argument5, ArgType.Integer);
					}
				}
				else if (argument is float[])
				{
					float[] array5 = argument as float[];
					foreach (float value in array5)
					{
						stream.WriteFloatArgument(value);
					}
				}
			}
			else
			{
				LogicException.ThrowLogicException("Unsupported argument type: " + argument.GetType().ToString());
			}
		}
	}

	private void WritelabelArgument(BinaryWriter stream, Label label)
	{
		int num = label.TargetInstruction.TargetAddress;
		if (num < 0)
		{
			_uncertainOfSomeInstructionSizes = true;
			num = (int)stream.BaseStream.Position;
		}
		int num2 = num - (int)stream.BaseStream.Position;
		if (BinaryWriterExtensions.ArgSize(num2 - 1) == 1)
		{
			stream.WriteIntArgument(num2 - 1, ArgType.Integer, isHandle: false, 1);
		}
		else if (BinaryWriterExtensions.ArgSize(num2 - 2) <= 2)
		{
			stream.WriteIntArgument(num2 - 2, ArgType.Integer, isHandle: false, 2);
		}
		else if (BinaryWriterExtensions.ArgSize(num2 - 3) <= 3)
		{
			stream.WriteIntArgument(num2 - 3, ArgType.Integer, isHandle: false, 3);
		}
		else
		{
			stream.WriteIntArgument(num2 - 5, ArgType.Integer, isHandle: false, 5);
		}
	}
}

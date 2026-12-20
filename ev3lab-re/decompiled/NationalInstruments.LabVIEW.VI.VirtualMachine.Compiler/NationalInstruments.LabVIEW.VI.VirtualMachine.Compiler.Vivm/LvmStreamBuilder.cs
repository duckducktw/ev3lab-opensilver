using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Rxe;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Emit.Vivm;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Vivm;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Lvm", Justification = "TODO")]
public class LvmStreamBuilder
{
	private ModuleBuilder _module;

	private static Dictionary<string, OpCode> _opCodeMap;

	private Dictionary<DataBuilder, object> _dataBuilderOffsetMap;

	private Dictionary<DataBuilder, VmbTypeBuilder> _dataBuilderTypeStreamMap;

	private bool _uncertainOfSomeInstructionSizes;

	private static Dictionary<NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit.ConditionCode, NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm.ConditionCode> _conditionCodeMap;

	private static Dictionary<string, OpCode> _int8OpCodeMap;

	private static Dictionary<string, OpCode> _int16OpCodeMap;

	private static Dictionary<string, OpCode> _int32OpCodeMap;

	private static Dictionary<string, OpCode> _float32OpCodeMap;

	private static Dictionary<string, OpCode> _float64OpCodeMap;

	private static Dictionary<string, OpCode> _objectOpCodeMap;

	private static Dictionary<TypePrim, Dictionary<string, OpCode>> _typeToMapMap;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static LvmStreamBuilder()
	{
		_opCodeMap = new Dictionary<string, OpCode>();
		_opCodeMap.Add("CodeEnd", OpCode.opHalt);
		_opCodeMap.Add("ObjectTrigger", OpCode.opTrigger);
		_opCodeMap.Add("ObjectWait", OpCode.opWaitFor);
		_opCodeMap.Add("Jump", OpCode.opBranch);
		_opCodeMap.Add("Call", OpCode.opCall);
		_opCodeMap.Add("Return", OpCode.opDone);
		_opCodeMap.Add("And", OpCode.opAnd);
		_opCodeMap.Add("Or", OpCode.opOr);
		_opCodeMap.Add("Xor", OpCode.opXor);
		_int8OpCodeMap = new Dictionary<string, OpCode>();
		_int8OpCodeMap.Add("Move", OpCode.opMoveInt8);
		_int8OpCodeMap.Add("Add", OpCode.opAddInt8);
		_int8OpCodeMap.Add("Multiply", OpCode.opMulInt8);
		_int8OpCodeMap.Add("Subtract", OpCode.opSubInt8);
		_int8OpCodeMap.Add("Divide", OpCode.opDivInt8);
		_int8OpCodeMap.Add("Modulo", OpCode.opModInt8);
		_int8OpCodeMap.Add("Compare", OpCode.opCompareInt8);
		_int8OpCodeMap.Add("CompareAndJump", OpCode.opCompareInt8);
		_int8OpCodeMap.Add("TestAndJump", OpCode.opCompareInt8);
		_int16OpCodeMap = new Dictionary<string, OpCode>();
		_int16OpCodeMap.Add("Move", OpCode.opMoveInt16);
		_int16OpCodeMap.Add("Add", OpCode.opAddInt16);
		_int16OpCodeMap.Add("Multiply", OpCode.opMulInt16);
		_int16OpCodeMap.Add("Subtract", OpCode.opSubInt16);
		_int16OpCodeMap.Add("Divide", OpCode.opDivInt16);
		_int16OpCodeMap.Add("Modulo", OpCode.opModInt16);
		_int16OpCodeMap.Add("Compare", OpCode.opCompareInt16);
		_int16OpCodeMap.Add("CompareAndJump", OpCode.opCompareInt16);
		_int16OpCodeMap.Add("TestAndJump", OpCode.opCompareInt16);
		_int32OpCodeMap = new Dictionary<string, OpCode>();
		_int32OpCodeMap.Add("Move", OpCode.opMoveInt32);
		_int32OpCodeMap.Add("Add", OpCode.opAddInt32);
		_int32OpCodeMap.Add("Multiply", OpCode.opMulInt32);
		_int32OpCodeMap.Add("Subtract", OpCode.opSubInt32);
		_int32OpCodeMap.Add("Divide", OpCode.opDivInt32);
		_int32OpCodeMap.Add("Modulo", OpCode.opModInt32);
		_int32OpCodeMap.Add("Compare", OpCode.opCompareInt32);
		_int32OpCodeMap.Add("CompareAndJump", OpCode.opCompareInt32);
		_int32OpCodeMap.Add("TestAndJump", OpCode.opCompareInt32);
		_float32OpCodeMap = new Dictionary<string, OpCode>();
		_float32OpCodeMap.Add("Move", OpCode.opMoveFloat32);
		_float32OpCodeMap.Add("Add", OpCode.opAddFloat32);
		_float32OpCodeMap.Add("Multiply", OpCode.opMulFloat32);
		_float32OpCodeMap.Add("Subtract", OpCode.opSubFloat32);
		_float32OpCodeMap.Add("Divide", OpCode.opDivFloat32);
		_float32OpCodeMap.Add("AbsoluteValue", OpCode.opTanFloat32);
		_float32OpCodeMap.Add("Sine", OpCode.opSineFloat32);
		_float32OpCodeMap.Add("Cosine", OpCode.opCosineFloat32);
		_float32OpCodeMap.Add("Tangent", OpCode.opTanFloat32);
		_float32OpCodeMap.Add("InverseSine", OpCode.opArcSineFloat32);
		_float32OpCodeMap.Add("InverseCosine", OpCode.opArcCosineFloat32);
		_float32OpCodeMap.Add("InverseTangent", OpCode.opArcTanFloat32);
		_float32OpCodeMap.Add("Compare", OpCode.opCompareFloat32);
		_float32OpCodeMap.Add("CompareAndJump", OpCode.opCompareFloat32);
		_float32OpCodeMap.Add("TestAndJump", OpCode.opCompareFloat32);
		_float64OpCodeMap = new Dictionary<string, OpCode>();
		_float64OpCodeMap.Add("Move", OpCode.opMoveFloat64);
		_float64OpCodeMap.Add("Add", OpCode.opAddFloat64);
		_float64OpCodeMap.Add("Multiply", OpCode.opMulFloat64);
		_float64OpCodeMap.Add("Subtract", OpCode.opSubFloat64);
		_float64OpCodeMap.Add("Divide", OpCode.opDivFloat64);
		_float64OpCodeMap.Add("AbsoluteValue", OpCode.opAbsFloat64);
		_float64OpCodeMap.Add("Sine", OpCode.opSineFloat64);
		_float64OpCodeMap.Add("Cosine", OpCode.opCosineFloat64);
		_float64OpCodeMap.Add("Tangent", OpCode.opTanFloat64);
		_float64OpCodeMap.Add("InverseSine", OpCode.opArcSineFloat64);
		_float64OpCodeMap.Add("InverseCosine", OpCode.opArcCosineFloat64);
		_float64OpCodeMap.Add("InverseTangent", OpCode.opArcTanFloat64);
		_float64OpCodeMap.Add("Compare", OpCode.opCompareFloat64);
		_float64OpCodeMap.Add("CompareAndJump", OpCode.opCompareFloat64);
		_float64OpCodeMap.Add("TestAndJump", OpCode.opCompareFloat64);
		_objectOpCodeMap = new Dictionary<string, OpCode>();
		_objectOpCodeMap.Add("Move", OpCode.opMoveObject);
		_typeToMapMap = new Dictionary<TypePrim, Dictionary<string, OpCode>>();
		_typeToMapMap.Add(TypePrim.Int8, _int8OpCodeMap);
		_typeToMapMap.Add(TypePrim.Int16, _int16OpCodeMap);
		_typeToMapMap.Add(TypePrim.Int32, _int32OpCodeMap);
		_typeToMapMap.Add(TypePrim.Float32, _float32OpCodeMap);
		_typeToMapMap.Add(TypePrim.Float64, _float64OpCodeMap);
		_typeToMapMap.Add(TypePrim.Object, _objectOpCodeMap);
		_conditionCodeMap = new Dictionary<NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit.ConditionCode, NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm.ConditionCode>();
		_conditionCodeMap.Add(NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit.ConditionCode.EqualTo, NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm.ConditionCode.EqualTo);
		_conditionCodeMap.Add(NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit.ConditionCode.NotEqualTo, NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm.ConditionCode.NotEqualTo);
		_conditionCodeMap.Add(NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit.ConditionCode.LessThan, NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm.ConditionCode.LessThan);
		_conditionCodeMap.Add(NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit.ConditionCode.GreaterThan, NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm.ConditionCode.GreaterThan);
		_conditionCodeMap.Add(NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit.ConditionCode.LessThanOrEqualTo, NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm.ConditionCode.LessThanOrEqualTo);
		_conditionCodeMap.Add(NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit.ConditionCode.GreaterThanOrEqualTo, NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm.ConditionCode.GreaterThanOrEqualTo);
	}

	public LvmStreamBuilder(ModuleBuilder module)
	{
		_module = module;
	}

	public byte[] GenerateBytes()
	{
		RemoveDuplicatesFromClumpDictionary();
		_uncertainOfSomeInstructionSizes = true;
		_dataBuilderOffsetMap = new Dictionary<DataBuilder, object>();
		_dataBuilderTypeStreamMap = new Dictionary<DataBuilder, VmbTypeBuilder>();
		VmbModuleBuilder vmbModuleBuilder = null;
		AllocateClumpIndexes();
		while (_uncertainOfSomeInstructionSizes)
		{
			_uncertainOfSomeInstructionSizes = false;
			_dataBuilderOffsetMap.Clear();
			_dataBuilderTypeStreamMap.Clear();
			vmbModuleBuilder = new VmbModuleBuilder();
			WriteTypeSections(vmbModuleBuilder);
			AllocateStorage(vmbModuleBuilder);
			WriteCodeSections(vmbModuleBuilder);
		}
		return vmbModuleBuilder.ToArray();
	}

	public void RemoveDuplicatesFromClumpDictionary()
	{
		foreach (ViBuilder value in _module.ViBuilders.Values)
		{
			Dictionary<int, ClumpBuilder> clumps = (from pair in value.Clumps
				group pair by pair.Value into @group
				select @group.First()).ToDictionary((KeyValuePair<int, ClumpBuilder> pair) => pair.Key, (KeyValuePair<int, ClumpBuilder> pair) => pair.Value);
			value.Clumps = clumps;
		}
	}

	public void AllocateClumpIndexes()
	{
		int num = 1;
		foreach (ViBuilder value in _module.ViBuilders.Values)
		{
			foreach (ClumpBuilder value2 in value.Clumps.Values)
			{
				value2.Index = num;
				if (value2 == value.RootClump && value.IsReentrant)
				{
					throw new NotImplementedException("Reentreant sub VIs not done");
				}
				num++;
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "vmbs", Justification = "TODO")]
	public void AllocateStorage(VmbModuleBuilder vmbs)
	{
		_module.Globals.Sort(DataBuilderExtensions.RXEDataBuilderComparer());
		foreach (DataBuilder global in _module.Globals)
		{
			if (global.Value == null)
			{
				VmbArg vmbArg = vmbs.DefineGlobal(_dataBuilderTypeStreamMap[global]);
				global.SetTargetOffset(vmbArg.IntegerValue, 0);
				_dataBuilderOffsetMap.Add(global, vmbArg);
			}
		}
		foreach (ViBuilder value in _module.ViBuilders.Values)
		{
			foreach (DataBuilder local in value.Locals)
			{
				VmbArg vmbArg2 = vmbs.DefineGlobal(_dataBuilderTypeStreamMap[local]);
				local.SetTargetOffset(vmbArg2.IntegerValue, 0);
				_dataBuilderOffsetMap.Add(local, vmbArg2);
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "vmbs", Justification = "TODO")]
	private void WriteTypeSections(VmbModuleBuilder vmbs)
	{
		foreach (DataBuilder global in _module.Globals)
		{
			_dataBuilderTypeStreamMap.Add(global, ConvertBuilderTypeToTypeStream(global.BuilderType));
		}
		foreach (ViBuilder value in _module.ViBuilders.Values)
		{
			foreach (DataBuilder local in value.Locals)
			{
				_dataBuilderTypeStreamMap.Add(local, ConvertBuilderTypeToTypeStream(local.BuilderType));
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public VmbTypeBuilder ConvertBuilderTypeToTypeStream(IDataType builderType)
	{
		return builderType.TypeCode switch
		{
			TypeCode.Boolean => new VmbTypeBuilder(TypePrim.Int8), 
			TypeCode.SByte => new VmbTypeBuilder(TypePrim.Int8), 
			TypeCode.Byte => new VmbTypeBuilder(TypePrim.UInt8), 
			TypeCode.UInt16 => new VmbTypeBuilder(TypePrim.Int16), 
			TypeCode.Int16 => new VmbTypeBuilder(TypePrim.Int16), 
			TypeCode.Int32 => new VmbTypeBuilder(TypePrim.Int32), 
			TypeCode.UInt32 => new VmbTypeBuilder(TypePrim.UInt32), 
			TypeCode.Single => new VmbTypeBuilder(TypePrim.Float32), 
			TypeCode.Double => new VmbTypeBuilder(TypePrim.Float64), 
			TypeCode.Object => new VmbTypeBuilder(TypePrim.Object), 
			_ => throw new NotSupportedException("Invalid type code"), 
		};
	}

	private void WriteCodeSections(VmbModuleBuilder vmbs)
	{
		foreach (ViBuilder value in _module.ViBuilders.Values)
		{
			VmbClumpBuilder vmbClumpBuilder = null;
			VmbVIBuilder vmbVIBuilder = null;
			foreach (KeyValuePair<int, ClumpBuilder> clump in value.Clumps)
			{
				if (vmbVIBuilder == null)
				{
					vmbVIBuilder = ((!value.IsSubVI) ? vmbs.DefineTopVI(vmbs.VoidType) : vmbs.DefineVI(vmbs.VoidType, vmbs.VoidType));
					vmbClumpBuilder = vmbVIBuilder;
				}
				else
				{
					vmbClumpBuilder = vmbs.DefineSubClump(clump.Value.FireCount, vmbVIBuilder);
				}
				foreach (Instruction instruction in clump.Value.CodeGenerator.Instructions)
				{
					if (instruction.TargetAddress < 0)
					{
						instruction.TargetAddress = vmbClumpBuilder.Position;
					}
					else if (instruction.TargetAddress != vmbClumpBuilder.Position)
					{
						_uncertainOfSomeInstructionSizes = true;
						instruction.TargetAddress = vmbClumpBuilder.Position;
					}
					WriteInstruction(vmbClumpBuilder, instruction);
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public void WriteInstruction(VmbClumpBuilder clumpStream, Instruction instruction)
	{
		object[] args = instruction.GetArgs();
		switch (instruction.OpName)
		{
		case "And":
		case "Or":
		case "Xor":
			clumpStream.WriteOpCode(_opCodeMap[instruction.OpName]);
			WriteArgument(clumpStream, args[1]);
			WriteArgument(clumpStream, args[2]);
			WriteArgument(clumpStream, args[0]);
			break;
		case "Not":
			clumpStream.WriteOpCode(OpCode.opXor);
			WriteArgument(clumpStream, 1);
			WriteArgument(clumpStream, args[1]);
			WriteArgument(clumpStream, args[0]);
			break;
		case "WaitMilliseconds":
			clumpStream.WriteOpCode(OpCode.opSleep);
			WriteArgument(clumpStream, args[0]);
			break;
		case "ObjectTrigger":
			clumpStream.WriteOpCode(OpCode.opTrigger);
			WriteArgument(clumpStream, args[0]);
			break;
		case "ObjectWait":
			clumpStream.WriteOpCode(OpCode.opWaitFor);
			WriteArgument(clumpStream, args[0]);
			break;
		case "Jump":
			clumpStream.WriteOpCode(OpCode.opBranch);
			WriteArgument(clumpStream, args[0]);
			break;
		case "TestAndJump":
		{
			Dictionary<string, OpCode> dictionary5 = _typeToMapMap[_dataBuilderTypeStreamMap[(DataBuilder)args[2]].Type];
			NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm.ConditionCode ccode = (((NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit.ConditionCode)args[0] != NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit.ConditionCode.EqualTo) ? ((NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm.ConditionCode)17) : NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm.ConditionCode.BranchIfTrueFlag);
			clumpStream.WriteOpCode(dictionary5[instruction.OpName]);
			clumpStream.WriteArg(ccode);
			WriteArgument(clumpStream, args[2]);
			clumpStream.WriteConstArgBytes(0);
			WriteArgument(clumpStream, args[1]);
			break;
		}
		case "Add":
		case "Subtract":
		case "Multiply":
		case "Divide":
		case "Modulo":
		{
			Dictionary<string, OpCode> dictionary4 = _typeToMapMap[_dataBuilderTypeStreamMap[(DataBuilder)args[1]].Type];
			clumpStream.WriteOpCode(dictionary4[instruction.OpName]);
			WriteArgument(clumpStream, args[1]);
			WriteArgument(clumpStream, args[2]);
			WriteArgument(clumpStream, args[0]);
			break;
		}
		case "CompareAndJump":
		case "Compare":
		{
			NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm.ConditionCode conditionCode = _conditionCodeMap[(NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit.ConditionCode)args[0]];
			if (instruction.OpName == "CompareAndJump")
			{
				conditionCode |= NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm.ConditionCode.BranchIfTrueFlag;
			}
			Dictionary<string, OpCode> dictionary3 = _typeToMapMap[_dataBuilderTypeStreamMap[(DataBuilder)args[2]].Type];
			clumpStream.WriteOpCode(dictionary3[instruction.OpName]);
			clumpStream.WriteArg(conditionCode);
			WriteArgument(clumpStream, args[2]);
			WriteArgument(clumpStream, args[3]);
			WriteArgument(clumpStream, args[1]);
			break;
		}
		case "Move":
		{
			VmbTypeBuilder vmbTypeBuilder = _dataBuilderTypeStreamMap[(DataBuilder)args[1]];
			VmbTypeBuilder vmbTypeBuilder2 = _dataBuilderTypeStreamMap[(DataBuilder)args[0]];
			if (vmbTypeBuilder.Type == vmbTypeBuilder2.Type)
			{
				Dictionary<string, OpCode> dictionary2 = _typeToMapMap[_dataBuilderTypeStreamMap[(DataBuilder)args[1]].Type];
				clumpStream.WriteOpCode(dictionary2[instruction.OpName]);
				WriteArgument(clumpStream, args[1]);
				WriteArgument(clumpStream, args[0]);
				break;
			}
			switch (vmbTypeBuilder2.Type)
			{
			case TypePrim.Int8:
				clumpStream.WriteOpCode(OpCode.opConverToInt8);
				break;
			case TypePrim.Int16:
				clumpStream.WriteOpCode(OpCode.opConverToInt16);
				break;
			case TypePrim.Int32:
				clumpStream.WriteOpCode(OpCode.opConverToInt32);
				break;
			case TypePrim.Float32:
				clumpStream.WriteOpCode(OpCode.opConverToFloat32);
				break;
			case TypePrim.Float64:
				clumpStream.WriteOpCode(OpCode.opConverToFloat64);
				break;
			case TypePrim.Object:
				clumpStream.WriteOpCode(OpCode.opConverToObject);
				break;
			default:
				throw new InvalidOperationException("Invalid conversation opCode");
			}
			clumpStream.WriteConstArgBytes((int)vmbTypeBuilder.Type);
			WriteArgument(clumpStream, args[1]);
			WriteArgument(clumpStream, args[0]);
			break;
		}
		case "AbsoluteValue":
		case "Sine":
		case "Cosine":
		case "Tangent":
		case "InverseSine":
		case "InverseCosine":
		case "InverseTangent":
		case "Sqrt":
		{
			Dictionary<string, OpCode> dictionary = _typeToMapMap[_dataBuilderTypeStreamMap[(DataBuilder)args[1]].Type];
			clumpStream.WriteOpCode(dictionary[instruction.OpName]);
			WriteArgument(clumpStream, args[1]);
			WriteArgument(clumpStream, args[0]);
			break;
		}
		case "CodeEnd":
			clumpStream.WriteOpCode(OpCode.opHalt);
			break;
		case "Return":
			clumpStream.WriteOpCode(OpCode.opDone);
			break;
		case "DigitalOut":
			clumpStream.WriteOpCode(OpCode.opDigitalOutput);
			WriteArgument(clumpStream, args[0]);
			WriteArgument(clumpStream, args[1]);
			break;
		case "Clear":
			clumpStream.WriteOpCode(OpCode.opClear);
			WriteArgument(clumpStream, args[0]);
			break;
		case "PenColor":
			clumpStream.WriteOpCode(OpCode.opPenColor);
			WriteArgument(clumpStream, args[0]);
			WriteArgument(clumpStream, args[1]);
			break;
		case "DrawCircle":
			clumpStream.WriteOpCode(OpCode.opDrawCircle);
			WriteArgument(clumpStream, args[0]);
			WriteArgument(clumpStream, args[1]);
			WriteArgument(clumpStream, args[2]);
			WriteArgument(clumpStream, args[3]);
			break;
		case "LineTo":
			clumpStream.WriteOpCode(OpCode.opLineTo);
			WriteArgument(clumpStream, args[0]);
			WriteArgument(clumpStream, args[1]);
			WriteArgument(clumpStream, args[2]);
			break;
		case "ArrayBuild":
			clumpStream.WriteOpCode(OpCode.opArrayBuild);
			break;
		case "ArrayConcatenate":
			clumpStream.WriteOpCode(OpCode.opArrayConcatenate);
			break;
		case "ArrayIndex":
			clumpStream.WriteOpCode(OpCode.opArrayIndex);
			WriteArgument(clumpStream, args[1]);
			WriteArgument(clumpStream, args[2]);
			WriteArgument(clumpStream, args[0]);
			break;
		case "ArrayReplaceSubset":
			clumpStream.WriteOpCode(OpCode.opArrayReplaceSubset);
			break;
		case "ArrayResize":
			clumpStream.WriteOpCode(OpCode.opArrayResize);
			break;
		case "ArraySize":
			clumpStream.WriteOpCode(OpCode.opArraySize);
			WriteArgument(clumpStream, args[1]);
			WriteArgument(clumpStream, args[0]);
			break;
		default:
			throw new InvalidOperationException("Invalid OpName");
		}
	}

	public void WriteLabelArgument(VmbClumpBuilder clumpStream, Label label)
	{
		int num = label.TargetInstruction.TargetAddress;
		if (num < 0)
		{
			_uncertainOfSomeInstructionSizes = true;
			num = clumpStream.Position;
		}
		clumpStream.WriteConstArgBytes(num);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void WriteArgument(VmbClumpBuilder clumpStream, object arg)
	{
		if (arg is DataBuilder)
		{
			DataBuilder dataBuilder = arg as DataBuilder;
			if (dataBuilder.StorageClass == StorageClass.Constant)
			{
				switch (dataBuilder.BuilderType.TypeCode)
				{
				case TypeCode.SByte:
					clumpStream.WriteConstArgBytes((sbyte)dataBuilder.Value);
					break;
				case TypeCode.Int16:
					clumpStream.WriteConstArgBytes((short)dataBuilder.Value);
					break;
				case TypeCode.Int32:
					clumpStream.WriteConstArgBytes((int)dataBuilder.Value);
					break;
				case TypeCode.Int64:
					clumpStream.WriteConstArgBytes((int)dataBuilder.Value);
					break;
				case TypeCode.Byte:
					((BinaryWriter)clumpStream).WriteConstArgBytes((uint)(byte)dataBuilder.Value);
					break;
				case TypeCode.UInt16:
					((BinaryWriter)clumpStream).WriteConstArgBytes((uint)(ushort)dataBuilder.Value);
					break;
				case TypeCode.UInt32:
					clumpStream.WriteConstArgBytes((uint)dataBuilder.Value);
					break;
				case TypeCode.UInt64:
					clumpStream.WriteConstArgBytes((uint)dataBuilder.Value);
					break;
				case TypeCode.Single:
					clumpStream.WriteConstArgBytes((float)dataBuilder.Value);
					break;
				case TypeCode.Double:
					clumpStream.WriteConstArgBytes((double)dataBuilder.Value);
					break;
				case TypeCode.Boolean:
					clumpStream.WriteConstArgBytes((!(bool)dataBuilder.Value) ? 1 : 0);
					break;
				default:
					LogicException.ThrowLogicException("Unrecognized argument type");
					break;
				}
			}
			else if (_module.Globals.Contains(dataBuilder))
			{
				clumpStream.WriteArg(new VmbArg((arg as DataBuilder).TargetOffset, ArgType.GlobalOffset));
			}
			else
			{
				clumpStream.WriteArg(new VmbArg((arg as DataBuilder).TargetOffset, ArgType.GlobalOffset));
			}
		}
		else if (arg is ViBuilder)
		{
			clumpStream.WriteConstArgBytes(0);
		}
		else if (arg is ClumpBuilder)
		{
			clumpStream.WriteConstArgBytes(((ClumpBuilder)arg).Index);
		}
		else if (arg is Label)
		{
			WriteLabelArgument(clumpStream, (Label)arg);
		}
		else
		{
			LogicException.ThrowLogicException("Unrecognized argument type");
		}
	}
}

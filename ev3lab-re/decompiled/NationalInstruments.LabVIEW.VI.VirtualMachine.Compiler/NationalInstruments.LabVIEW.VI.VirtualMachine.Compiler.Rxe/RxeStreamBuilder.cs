using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Rxe;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
public class RxeStreamBuilder
{
	private Dictionary<DataBuilder, ushort> _dsTocs;

	private Dictionary<ViBuilder, List<Parameter>> _viToDefaultParameterMap;

	private ModuleBuilder _module;

	private ushort _dynamicStart;

	private static Dictionary<string, RxeOpCode> _opCodeMap;

	private static Dictionary<ConditionCode, RxeConditionCode> _conditionCodeMap;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static RxeStreamBuilder()
	{
		_conditionCodeMap = new Dictionary<ConditionCode, RxeConditionCode>();
		_conditionCodeMap.Add(ConditionCode.EqualTo, RxeConditionCode.EqualTo);
		_conditionCodeMap.Add(ConditionCode.GreaterThan, RxeConditionCode.GreaterThan);
		_conditionCodeMap.Add(ConditionCode.GreaterThanOrEqualTo, RxeConditionCode.GreaterThanOrEqualTo);
		_conditionCodeMap.Add(ConditionCode.LessThan, RxeConditionCode.LessThan);
		_conditionCodeMap.Add(ConditionCode.LessThanOrEqualTo, RxeConditionCode.LessThanOrEqualTo);
		_conditionCodeMap.Add(ConditionCode.NotEqualTo, RxeConditionCode.NotEqualTo);
		_opCodeMap = new Dictionary<string, RxeOpCode>();
		_opCodeMap.Add("Move", RxeOpCode.Move);
		_opCodeMap.Add("Add", RxeOpCode.Add);
		_opCodeMap.Add("Multiply", RxeOpCode.Multiply);
		_opCodeMap.Add("Subtract", RxeOpCode.Subtract);
		_opCodeMap.Add("Divide", RxeOpCode.Divide);
		_opCodeMap.Add("Modulo", RxeOpCode.Modulo);
		_opCodeMap.Add("Sqrt", RxeOpCode.SquareRoot);
		_opCodeMap.Add("AbsoluteValue", RxeOpCode.Absolute);
		_opCodeMap.Add("And", RxeOpCode.And);
		_opCodeMap.Add("Not", RxeOpCode.Not);
		_opCodeMap.Add("Or", RxeOpCode.Or);
		_opCodeMap.Add("Xor", RxeOpCode.Xor);
		_opCodeMap.Add("ArrayIndex", RxeOpCode.Index);
		_opCodeMap.Add("ArrayBuild", RxeOpCode.ArrayBuild);
		_opCodeMap.Add("ArraySize", RxeOpCode.ArraySize);
		_opCodeMap.Add("ArrayReplaceSubset", RxeOpCode.Replace);
		_opCodeMap.Add("ArrayInit", RxeOpCode.ArrayInit);
		_opCodeMap.Add("ArraySubset", RxeOpCode.ArraySubset);
		_opCodeMap.Add("ToString", RxeOpCode.NumToString);
		_opCodeMap.Add("StringConcatenate", RxeOpCode.StringCat);
		_opCodeMap.Add("StringSubset", RxeOpCode.StringSubset);
		_opCodeMap.Add("StringToByteArray", RxeOpCode.StringToByteArray);
		_opCodeMap.Add("StringToNum", RxeOpCode.StringToNum);
		_opCodeMap.Add("Compare", RxeOpCode.Compare);
		_opCodeMap.Add("CompareAndJump", RxeOpCode.BranchCompare);
		_opCodeMap.Add("TestAndJump", RxeOpCode.BranchTest);
		_opCodeMap.Add("Jump", RxeOpCode.Jump);
		_opCodeMap.Add("Call", RxeOpCode.SubroutineCall);
		_opCodeMap.Add("Return", RxeOpCode.SubroutineReturn);
		_opCodeMap.Add("Wait", RxeOpCode.Wait);
		_opCodeMap.Add("WaitMilliseconds", RxeOpCode.Wait);
		_opCodeMap.Add("RxeSysCall", RxeOpCode.SystemCall);
		_opCodeMap.Add("CodeEnd", RxeOpCode.FinishClump);
		_opCodeMap.Add("RxeFinishClumpImmediate", RxeOpCode.FinishClumpImmediate);
		_opCodeMap.Add("RxeGetIn", RxeOpCode.GetIn);
		_opCodeMap.Add("RxeSetIn", RxeOpCode.SetIn);
		_opCodeMap.Add("RxeGetOut", RxeOpCode.GetOut);
		_opCodeMap.Add("RxeSetOut", RxeOpCode.SetOut);
		_opCodeMap.Add("RxeGetTick", RxeOpCode.GetTickCount);
		_opCodeMap.Add("RxeStopProgram", RxeOpCode.Stop);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
	public static RxeOpCode ConvertToToRxeOpCode(string opName)
	{
		return _opCodeMap[opName];
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
	public static RxeConditionCode ConvertToRxeConditionCode(ConditionCode cc)
	{
		return _conditionCodeMap[cc];
	}

	public RxeStreamBuilder(ModuleBuilder model)
	{
		_module = model;
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "TODO")]
	public byte[] GenerateBytes()
	{
		_dsTocs = new Dictionary<DataBuilder, ushort>();
		_viToDefaultParameterMap = new Dictionary<ViBuilder, List<Parameter>>();
		_TraverseForClones(_module.ViBuilders.Values.Where((ViBuilder vi) => !vi.IsSubVI).Single());
		GlobalizeLocals();
		PopulateDefaultParameterLists();
		_module.Globals.Sort(DataBuilderExtensions.RXEDataBuilderComparer());
		MemoryStream memoryStream = new MemoryStream();
		MemoryStream staticDataStream = new MemoryStream();
		WriteFileHeader(memoryStream);
		ushort i = 0;
		ushort nextOffset = 0;
		ushort arrayIndex = 1;
		WriteDataSpace(memoryStream, staticDataStream, _module.Globals, ref i, ref nextOffset, ref arrayIndex);
		WriteDynamicData(memoryStream, staticDataStream);
		int num = 0;
		foreach (ViBuilder value in _module.ViBuilders.Values)
		{
			foreach (ClumpBuilder value2 in value.Clumps.Values)
			{
				foreach (Instruction instruction in value2.CodeGenerator.Instructions)
				{
					instruction.TargetAddress = num;
					num += InstructionSize(instruction);
				}
			}
		}
		WriteClumpRecord(memoryStream);
		if (memoryStream.Position % 2 != 0)
		{
			memoryStream.WriteByte(byte.MaxValue);
		}
		foreach (ViBuilder value3 in _module.ViBuilders.Values)
		{
			foreach (ClumpBuilder value4 in value3.Clumps.Values)
			{
				foreach (Instruction instruction2 in value4.CodeGenerator.Instructions)
				{
					WriteInstruction(memoryStream, instruction2);
				}
			}
		}
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream.ToArray();
	}

	private void PopulateDefaultParameterLists()
	{
		foreach (ViBuilder value in _module.ViBuilders.Values)
		{
			List<Parameter> list = new List<Parameter>();
			foreach (Parameter parameter in value.Parameters)
			{
				DataBuilder dataBuilder = _module.DefineGlobal(parameter.DataBuilder.BuilderType, parameter.DataBuilder.Value);
				Parameter item = new Parameter(dataBuilder, dataBuilder.BuilderType, parameter.ConnectorIndex, parameter.IsInput, parameter.IsOutput);
				list.Add(item);
			}
			_viToDefaultParameterMap.Add(value, list);
		}
	}

	private void _TraverseForClones(ViBuilder viBuilder)
	{
		foreach (ClumpBuilder value in viBuilder.Clumps.Values)
		{
			value.CodeGenerator.Instructions.GetEnumerator();
			foreach (Instruction instruction in value.CodeGenerator.Instructions)
			{
				if (instruction is CallInstruction)
				{
					CallInstruction callInstruction = instruction as CallInstruction;
					ViBuilder vI = callInstruction.VI;
					if (vI.IsReentrant && callInstruction.ReentrantIndex > 0)
					{
						ViBuilder vi = _createReentrantClone(vI, callInstruction.ReentrantIndex);
						callInstruction.Update(vi);
					}
					_TraverseForClones(vI);
				}
			}
		}
	}

	private ViBuilder _createReentrantClone(ViBuilder vi, int ReentrantIndex)
	{
		ViBuilder viBuilder = _module.DefineVI(vi.Name + ":" + ReentrantIndex.ToString(CultureInfo.InvariantCulture), isReentrant: true);
		Dictionary<object, object> dictionary = new Dictionary<object, object>();
		foreach (DataBuilder local in vi.Locals)
		{
			DataBuilder value = viBuilder.DefineLocal(local.BuilderType, local.Value);
			dictionary[local] = value;
		}
		foreach (Parameter parameter in vi.Parameters)
		{
			Parameter item = new Parameter((DataBuilder)dictionary[parameter.DataBuilder], parameter.DataBuilder.BuilderType, parameter.ConnectorIndex, parameter.IsInput, parameter.IsOutput);
			viBuilder.Parameters.Add(item);
		}
		foreach (KeyValuePair<int, ClumpBuilder> clump in vi.Clumps)
		{
			ClumpBuilder clumpBuilder = viBuilder.DefineOrGetClump(clump.Key);
			clumpBuilder.FireCount = clump.Value.FireCount;
			if (clump.Value.CallingClumpStore != null)
			{
				clumpBuilder.CallingClumpStore = (DataBuilder)dictionary[clump.Value.CallingClumpStore];
			}
			dictionary[clump.Value] = clumpBuilder;
		}
		foreach (ClumpBuilder value2 in vi.Clumps.Values)
		{
			ClumpBuilder clumpBuilder2 = (ClumpBuilder)dictionary[value2];
			foreach (Label label2 in value2.CodeGenerator.Labels)
			{
				Label label = clumpBuilder2.CodeGenerator.DefineLabel();
				label.TargetInstructionIndex = label2.TargetInstructionIndex;
				dictionary[label2] = label;
			}
			foreach (ClumpBuilder dependent in value2._DependentList)
			{
				clumpBuilder2._DependentList.Add((ClumpBuilder)dictionary[dependent]);
			}
			foreach (Instruction instruction in value2.CodeGenerator.Instructions)
			{
				Instruction item2 = instruction.Clone(dictionary);
				clumpBuilder2.CodeGenerator.Instructions.Add(item2);
			}
		}
		return viBuilder;
	}

	private void GlobalizeLocals()
	{
		foreach (ViBuilder value in _module.ViBuilders.Values)
		{
			value.Parameters.Sort(Parameter.ParameterComparer(compareByType: false));
			foreach (DataBuilder local in value.Locals)
			{
				_module.Globals.Add(local);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private int InstructionSize(Instruction instruction)
	{
		RxeOpCode rxeOpCode = ConvertToToRxeOpCode(instruction.OpName);
		if (instruction is CompareInstruction)
		{
			return 8;
		}
		if (instruction is BranchInstruction)
		{
			return 4;
		}
		if (instruction is ConditionalBranchInstruction)
		{
			return rxeOpCode switch
			{
				RxeOpCode.BranchTest => 6, 
				RxeOpCode.BranchCompare => 8, 
				_ => throw new NotImplementedException(), 
			};
		}
		if (instruction is GeneralInstruction)
		{
			List<object> arguments = (instruction as GeneralInstruction).Arguments;
			return (arguments.Count + 1) * 2;
		}
		if (instruction is CodeEndInstruction)
		{
			if (instruction.OpName == "CodeEnd")
			{
				return 6;
			}
			return 4;
		}
		if (instruction is CallInstruction)
		{
			List<Parameter> arguments2 = (instruction as CallInstruction).Arguments;
			if ((instruction as CallInstruction).VI.IsReentrant)
			{
				return 6 + arguments2.Count * 6;
			}
			return 14 + arguments2.Count * 6;
		}
		if (instruction is ClumpInstruction)
		{
			return rxeOpCode switch
			{
				RxeOpCode.FinishClumpImmediate => 4, 
				RxeOpCode.SubroutineCall => 6, 
				_ => throw new NotImplementedException(), 
			};
		}
		if (instruction is ImmediateValueInstruction)
		{
			return 6;
		}
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void WriteInstruction(MemoryStream stream, Instruction instruction)
	{
		if (instruction is CompareInstruction)
		{
			WriteCompareInstruction(stream, instruction as CompareInstruction);
			return;
		}
		if (instruction is ConditionalBranchInstruction)
		{
			WriteConditionalBranchInstruction(stream, instruction as ConditionalBranchInstruction);
			return;
		}
		if (instruction is BranchInstruction)
		{
			WriteBranchInstruction(stream, instruction as BranchInstruction);
			return;
		}
		if (instruction is GeneralInstruction || instruction.OpName == "Return")
		{
			WriteVarArgInstruction(stream, instruction);
			return;
		}
		if (instruction is CodeEndInstruction)
		{
			WriteClumpEndInstruction(stream, instruction as CodeEndInstruction);
			return;
		}
		if (instruction is ClumpInstruction)
		{
			WriteClumpInstruction(stream, instruction as ClumpInstruction);
			return;
		}
		if (instruction is CallInstruction)
		{
			WriteCallInstruction(stream, instruction as CallInstruction);
			return;
		}
		if (instruction is ImmediateValueInstruction)
		{
			WriteImmediateValueInstruction(stream, instruction as ImmediateValueInstruction);
			return;
		}
		throw new NotImplementedException();
	}

	private void WriteClumpInstruction(MemoryStream stream, ClumpInstruction clumpInstruction)
	{
		RxeOpCode rxeOpCode = ConvertToToRxeOpCode(clumpInstruction.OpName);
		if (RxeOpCode.SubroutineCall == rxeOpCode)
		{
			stream.WriteByte((byte)rxeOpCode);
			byte value = 96;
			stream.WriteByte(value);
			byte[] bytes = BitConverter.GetBytes((ushort)clumpInstruction.Clump.Index);
			stream.Write(bytes, 0, bytes.Length);
			bytes = BitConverter.GetBytes(_dsTocs[clumpInstruction.Clump.CallingClumpStore]);
			stream.Write(bytes, 0, bytes.Length);
		}
		else if (RxeOpCode.FinishClumpImmediate == rxeOpCode)
		{
			stream.WriteByte((byte)rxeOpCode);
			byte value2 = 64;
			stream.WriteByte(value2);
			byte[] bytes2 = BitConverter.GetBytes((ushort)clumpInstruction.Clump.Index);
			stream.Write(bytes2, 0, bytes2.Length);
		}
	}

	private void WriteCallInstruction(MemoryStream stream, CallInstruction callInstruction)
	{
		byte value;
		byte[] bytes;
		if (!callInstruction.VI.IsReentrant)
		{
			stream.WriteByte(44);
			value = 64;
			stream.WriteByte(value);
			bytes = BitConverter.GetBytes(_dsTocs[callInstruction.VI.MyMutex]);
			stream.Write(bytes, 0, bytes.Length);
		}
		IEnumerable<Parameter> enumerable = callInstruction.VI.Parameters.Where((Parameter p) => p.IsInput);
		IEnumerable<Parameter> enumerable2 = callInstruction.Arguments.Where((Parameter p) => p.IsInput);
		IEnumerable<Parameter> enumerable3 = _viToDefaultParameterMap[callInstruction.VI].Where((Parameter p) => p.IsInput);
		IEnumerator<Parameter> enumerator = enumerable2.GetEnumerator();
		IEnumerator<Parameter> enumerator2 = enumerable.GetEnumerator();
		IEnumerator<Parameter> enumerator3 = enumerable3.GetEnumerator();
		while (enumerator.MoveNext() && enumerator2.MoveNext() && enumerator3.MoveNext())
		{
			if (enumerator.Current.DataBuilder != null)
			{
				stream.WriteByte(27);
				value = 96;
				stream.WriteByte(value);
				bytes = BitConverter.GetBytes(_dsTocs[enumerator2.Current.DataBuilder]);
				stream.Write(bytes, 0, bytes.Length);
				bytes = BitConverter.GetBytes(_dsTocs[enumerator.Current.DataBuilder]);
				stream.Write(bytes, 0, bytes.Length);
			}
			else
			{
				stream.WriteByte(27);
				value = 96;
				stream.WriteByte(value);
				bytes = BitConverter.GetBytes(_dsTocs[enumerator2.Current.DataBuilder]);
				stream.Write(bytes, 0, bytes.Length);
				bytes = BitConverter.GetBytes(_dsTocs[enumerator3.Current.DataBuilder]);
				stream.Write(bytes, 0, bytes.Length);
			}
		}
		stream.WriteByte(46);
		value = 96;
		stream.WriteByte(value);
		bytes = BitConverter.GetBytes((ushort)callInstruction.VI.RootClump.Index);
		stream.Write(bytes, 0, bytes.Length);
		bytes = BitConverter.GetBytes(_dsTocs[callInstruction.VI.RootClump.CallingClumpStore]);
		stream.Write(bytes, 0, bytes.Length);
		IEnumerable<Parameter> enumerable4 = callInstruction.VI.Parameters.Where((Parameter p) => p.IsOutput);
		IEnumerable<Parameter> enumerable5 = callInstruction.Arguments.Where((Parameter p) => p.IsOutput);
		enumerator = enumerable4.GetEnumerator();
		enumerator2 = enumerable5.GetEnumerator();
		while (enumerator.MoveNext() && enumerator2.MoveNext())
		{
			stream.WriteByte(27);
			value = 96;
			stream.WriteByte(value);
			bytes = BitConverter.GetBytes(_dsTocs[enumerator2.Current.DataBuilder]);
			stream.Write(bytes, 0, bytes.Length);
			bytes = BitConverter.GetBytes(_dsTocs[enumerator.Current.DataBuilder]);
			stream.Write(bytes, 0, bytes.Length);
		}
		if (!callInstruction.VI.IsReentrant)
		{
			stream.WriteByte(45);
			value = 64;
			stream.WriteByte(value);
			bytes = BitConverter.GetBytes(_dsTocs[callInstruction.VI.MyMutex]);
			stream.Write(bytes, 0, bytes.Length);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void WriteBranchInstruction(MemoryStream stream, BranchInstruction instruction)
	{
		RxeOpCode rxeOpCode = ConvertToToRxeOpCode(instruction.OpName);
		LogicException.Assert(rxeOpCode == RxeOpCode.Jump);
		stream.WriteByte((byte)rxeOpCode);
		stream.WriteByte(64);
		int num = (instruction.Label.TargetInstruction.TargetAddress - instruction.TargetAddress) / 2;
		byte[] bytes = BitConverter.GetBytes((short)num);
		stream.Write(bytes, 0, bytes.Length);
	}

	private void WriteConditionalBranchInstruction(MemoryStream stream, ConditionalBranchInstruction instruction)
	{
		RxeOpCode rxeOpCode = ConvertToToRxeOpCode(instruction.OpName);
		RxeConditionCode rxeConditionCode = ConvertToRxeConditionCode(instruction.ConditionCode);
		if (RxeOpCode.BranchTest == rxeOpCode)
		{
			stream.WriteByte((byte)rxeOpCode);
			stream.WriteByte((byte)(0x60 | (byte)rxeConditionCode));
			int num = (instruction.Label.TargetInstruction.TargetAddress - instruction.TargetAddress) / 2;
			byte[] bytes = BitConverter.GetBytes((short)num);
			stream.Write(bytes, 0, bytes.Length);
			bytes = BitConverter.GetBytes(_dsTocs[instruction.CompareOperand1]);
			stream.Write(bytes, 0, bytes.Length);
		}
		else if (RxeOpCode.BranchCompare == rxeOpCode)
		{
			stream.WriteByte((byte)rxeOpCode);
			stream.WriteByte((byte)(0x80 | (byte)rxeConditionCode));
			int num2 = (instruction.Label.TargetInstruction.TargetAddress - instruction.TargetAddress) / 2;
			byte[] bytes2 = BitConverter.GetBytes((short)num2);
			stream.Write(bytes2, 0, bytes2.Length);
			bytes2 = BitConverter.GetBytes(_dsTocs[instruction.CompareOperand1]);
			stream.Write(bytes2, 0, bytes2.Length);
			bytes2 = BitConverter.GetBytes(_dsTocs[instruction.CompareOperand2]);
			stream.Write(bytes2, 0, bytes2.Length);
		}
	}

	private void WriteCompareInstruction(MemoryStream stream, CompareInstruction instruction)
	{
		RxeOpCode rxeOpCode = ConvertToToRxeOpCode(instruction.OpName);
		stream.WriteByte((byte)rxeOpCode);
		byte b = 128;
		b |= (byte)instruction.ConditionCode;
		stream.WriteByte(b);
		byte[] bytes = BitConverter.GetBytes(_dsTocs[instruction.Operand1]);
		stream.Write(bytes, 0, bytes.Length);
		bytes = BitConverter.GetBytes(_dsTocs[instruction.Operand2]);
		stream.Write(bytes, 0, bytes.Length);
		bytes = BitConverter.GetBytes(_dsTocs[instruction.CompareResult]);
		stream.Write(bytes, 0, bytes.Length);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void WriteVarArgInstruction(MemoryStream stream, Instruction instruction)
	{
		RxeOpCode rxeOpCode = ConvertToToRxeOpCode(instruction.OpName);
		stream.WriteByte((byte)rxeOpCode);
		bool flag = false;
		if (instruction is GeneralInstruction)
		{
			flag = (instruction as GeneralInstruction).IsVarArg;
		}
		if (flag)
		{
			stream.WriteByte(224);
		}
		else
		{
			int num = InstructionSize(instruction);
			LogicException.Assert(num < 14);
			stream.WriteByte((byte)(num << 4));
		}
		byte[] array = null;
		object[] args = instruction.GetArgs();
		foreach (object obj in args)
		{
			if (obj is DataBuilder key)
			{
				array = BitConverter.GetBytes(_dsTocs[key]);
			}
			else if (obj is short)
			{
				array = BitConverter.GetBytes((short)obj);
			}
			else
			{
				LogicException.Assert(assertion: false, "Invalid argument type");
			}
			stream.Write(array, 0, array.Length);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void WriteClumpEndInstruction(MemoryStream stream, CodeEndInstruction instruction)
	{
		RxeOpCode rxeOpCode = ConvertToToRxeOpCode(instruction.OpName);
		ushort value;
		ushort value2;
		if (instruction.OwningClump._DependentList.Count == 0)
		{
			value = ushort.MaxValue;
			value2 = ushort.MaxValue;
		}
		else
		{
			value = 0;
			value2 = (ushort)(instruction.OwningClump._DependentList.Count - 1);
		}
		stream.WriteByte((byte)rxeOpCode);
		stream.WriteByte(96);
		byte[] bytes = BitConverter.GetBytes(value);
		stream.Write(bytes, 0, bytes.Length);
		bytes = BitConverter.GetBytes(value2);
		stream.Write(bytes, 0, bytes.Length);
	}

	private void WriteImmediateValueInstruction(MemoryStream stream, ImmediateValueInstruction instruction)
	{
		RxeOpCode rxeOpCode = ConvertToToRxeOpCode(instruction.OpName);
		stream.WriteByte((byte)rxeOpCode);
		stream.WriteByte(96);
		byte[] bytes = BitConverter.GetBytes(instruction.Value);
		stream.Write(bytes, 0, bytes.Length);
		bytes = BitConverter.GetBytes(_dsTocs[instruction.Arg1]);
		stream.Write(bytes, 0, bytes.Length);
	}

	private void WriteClumpRecord(MemoryStream stream)
	{
		int num = 0;
		long position = stream.Position;
		foreach (ViBuilder value in _module.ViBuilders.Values)
		{
			foreach (ClumpBuilder value2 in value.Clumps.Values)
			{
				stream.WriteByte((byte)value2.FireCount);
				stream.WriteByte((byte)value2._DependentList.Count);
				int targetAddress = value2.CodeGenerator.Instructions[0].TargetAddress;
				WriteUInt16ToStream((ushort)(targetAddress / 2), stream);
				value2.Index = num;
				num++;
			}
		}
		foreach (ViBuilder value3 in _module.ViBuilders.Values)
		{
			foreach (ClumpBuilder value4 in value3.Clumps.Values)
			{
				foreach (ClumpBuilder dependent in value4._DependentList)
				{
					stream.WriteByte((byte)dependent.Index);
				}
			}
		}
		if (position == stream.Position)
		{
			LogicException.Assert(assertion: false);
			byte[] array = new byte[4];
			byte[] array2 = array;
			stream.Write(array2, 0, array2.Length);
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private ushort GetDefaultDynamicDataSize()
	{
		ushort size = 0;
		bool insideStream = false;
		int arrayCount = 0;
		foreach (DataBuilder item in _module.Globals.Where((DataBuilder global) => global.IsCluster))
		{
			ClusterDefaultDynamicDataHelper(item, ref insideStream, ref arrayCount, ref size);
		}
		foreach (DataBuilder item2 in _module.Globals.Where((DataBuilder global) => global.IsArray && global.Value != null))
		{
			if (insideStream)
			{
				size = (ushort)((size % 4 == 0) ? size : (size + (4 - size % 4)));
			}
			if (item2.Value is double[])
			{
				size += (ushort)(((double[])item2.Value).Length * 4);
				insideStream = true;
			}
			else if (item2.Value is float[])
			{
				size += (ushort)(((float[])item2.Value).Length * 4);
				insideStream = true;
			}
			else if (item2.Value is int[] || item2.Value is uint[])
			{
				size += (ushort)(((int[])item2.Value).Length * 4);
				insideStream = true;
			}
			else if (item2.Value is short[] || item2.Value is ushort[])
			{
				size += (ushort)(((short[])item2.Value).Length * 2);
				insideStream = true;
			}
			else if (item2.Value is byte[] || item2.Value is sbyte[])
			{
				size += (ushort)((byte[])item2.Value).Length;
				insideStream = true;
			}
			else if (item2.Value is bool[])
			{
				size += (ushort)((bool[])item2.Value).Length;
				insideStream = true;
			}
			else if (item2.Value is string)
			{
				char[] chars = ((string)item2.Value).ToCharArray();
				Encoding uTF = Encoding.UTF8;
				byte[] bytes = uTF.GetBytes(chars);
				size += (ushort)bytes.Length;
				insideStream = true;
			}
			else if (item2.Value != null)
			{
				throw new NotImplementedException();
			}
		}
		while (size % 4 != 0)
		{
			size++;
		}
		foreach (DataBuilder item3 in _module.Globals.Where((DataBuilder global) => global.IsArray))
		{
			_ = item3;
			size += 10;
		}
		size += (ushort)(arrayCount * 10);
		return (ushort)(size + 10);
	}

	private void ClusterDefaultDynamicDataHelper(DataBuilder db, ref bool insideStream, ref int arrayCount, ref ushort size)
	{
		foreach (DataBuilder field in db.Fields)
		{
			if (field.IsArray)
			{
				if (insideStream && field.Value != null)
				{
					size = (ushort)((size % 4 == 0) ? size : (size + (4 - size % 4)));
				}
				if (field.Value is int[] || field.Value is uint[])
				{
					size += (ushort)(((int[])field.Value).Length * 4);
				}
				else if (field.Value is short[] || field.Value is short[])
				{
					size += (ushort)(((short[])field.Value).Length * 2);
				}
				else if (field.Value is byte[] || field.Value is sbyte[])
				{
					size += (ushort)((byte[])field.Value).Length;
				}
				else if (field.Value is bool[])
				{
					size += (ushort)((bool[])field.Value).Length;
				}
				else if (field.Value is string)
				{
					char[] chars = ((string)field.Value).ToCharArray();
					Encoding uTF = Encoding.UTF8;
					byte[] bytes = uTF.GetBytes(chars);
					size += (ushort)bytes.Length;
				}
				else if (field.Value != null)
				{
					throw new NotImplementedException();
				}
				insideStream = true;
				arrayCount++;
			}
			else if (field.IsCluster)
			{
				ClusterDefaultDynamicDataHelper(field, ref insideStream, ref arrayCount, ref size);
			}
		}
	}

	private ushort GetDynamicDataOffset()
	{
		ushort num = 0;
		foreach (DataBuilder global in _module.Globals)
		{
			num += (ushort)global.GetRXEStaticSizeInRam(num);
		}
		num = (ushort)((num % 4 == 0) ? num : (num + (4 - num % 4)));
		foreach (DataBuilder item in _module.Globals.Where((DataBuilder var) => var.IsCluster))
		{
			ClusterDynamicDataOffsetHelper(item, ref num);
		}
		foreach (DataBuilder item2 in _module.Globals.Where((DataBuilder var) => var.IsArray))
		{
			ArrayOffsetHelper(item2, ref num);
		}
		return (ushort)((num % 4 == 0) ? num : (num + (4 - num % 4)));
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ArrayOffsetHelper(DataBuilder db, ref ushort offset)
	{
		offset = (ushort)((offset % 4 == 0) ? offset : (offset + (4 - offset % 4)));
		if (db.Value == null)
		{
			return;
		}
		if (db.Value is double[])
		{
			offset += (ushort)(((double[])db.Value).Length * 4);
			return;
		}
		if (db.Value is float[])
		{
			offset += (ushort)(((float[])db.Value).Length * 4);
			return;
		}
		if (db.Value is int[] || db.Value is uint[])
		{
			offset += (ushort)(((int[])db.Value).Length * 4);
			return;
		}
		if (db.Value is short[] || db.Value is ushort[])
		{
			offset += (ushort)(((short[])db.Value).Length * 2);
			return;
		}
		if (db.Value is byte[] || db.Value is sbyte[])
		{
			offset += (ushort)((byte[])db.Value).Length;
			return;
		}
		if (db.Value is bool[])
		{
			offset += (ushort)((bool[])db.Value).Length;
			return;
		}
		if (db.Value is string)
		{
			char[] chars = ((string)db.Value).ToCharArray();
			Encoding uTF = Encoding.UTF8;
			byte[] bytes = uTF.GetBytes(chars);
			offset += (ushort)bytes.Length;
			return;
		}
		throw new NotImplementedException();
	}

	private void ClusterDynamicDataOffsetHelper(DataBuilder db, ref ushort offset)
	{
		foreach (DataBuilder field in db.Fields)
		{
			if (field.IsCluster)
			{
				ClusterDynamicDataOffsetHelper(field, ref offset);
			}
			else if (field.IsArray)
			{
				ArrayOffsetHelper(field, ref offset);
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM005:BranchVariableMustBeInRangeOfCondition", Justification = "TODO")]
	private void WriteFileHeader(MemoryStream stream)
	{
		byte[] array = new byte[16]
		{
			77, 105, 110, 100, 115, 116, 111, 114, 109, 115,
			78, 88, 84, 0, 0, 5
		};
		stream.Write(array, 0, array.Length);
		ushort dstocRecordCount = GetDstocRecordCount();
		WriteUInt16ToStream(dstocRecordCount, stream);
		ushort num = 0;
		foreach (DataBuilder global in _module.Globals)
		{
			num += (ushort)global.GetRXEStaticSizeInRam(num);
		}
		ushort num2 = num;
		ushort defaultDynamicDataSize = GetDefaultDynamicDataSize();
		num2 += defaultDynamicDataSize;
		int num3 = num % 4;
		if (num3 != 0)
		{
			num += (ushort)(4 - num3);
			num2 += (ushort)(4 - num3);
		}
		WriteUInt16ToStream(num2, stream);
		WriteUInt16ToStream(num, stream);
		ushort num4 = 0;
		foreach (DataBuilder item in _module.Globals.Where((DataBuilder global) => global.IsCluster))
		{
			num4 += ClusterDefaultStaticDataHelper(item);
		}
		foreach (DataBuilder item2 in _module.Globals.Where((DataBuilder global) => global.GetFlags() == 0 && !global.IsCluster))
		{
			num4 += (ushort)item2.GetRXEStaticSizeInRam(num4);
		}
		num4 += GetDefaultDynamicDataSize();
		WriteUInt16ToStream(num4, stream);
		ushort value = (ushort)(num4 - defaultDynamicDataSize);
		WriteUInt16ToStream(value, stream);
		WriteUInt16ToStream(defaultDynamicDataSize, stream);
		if (defaultDynamicDataSize > 10)
		{
			WriteUInt16ToStream(1, stream);
		}
		else
		{
			WriteUInt16ToStream(0, stream);
		}
		WriteUInt16ToStream(0, stream);
		ushort dynamicDataOffset = GetDynamicDataOffset();
		WriteUInt16ToStream(dynamicDataOffset, stream);
		ushort num5 = 0;
		foreach (ViBuilder value2 in _module.ViBuilders.Values)
		{
			num5 += (ushort)value2.Clumps.Count;
		}
		if (num5 == 0)
		{
			num5 = 1;
		}
		WriteUInt16ToStream(num5, stream);
		ushort num6 = 0;
		foreach (ViBuilder value3 in _module.ViBuilders.Values)
		{
			foreach (ClumpBuilder value4 in value3.Clumps.Values)
			{
				foreach (Instruction instruction in value4.CodeGenerator.Instructions)
				{
					num6 += (ushort)InstructionSize(instruction);
				}
			}
		}
		num6 /= 2;
		WriteUInt16ToStream(num6, stream);
	}

	private ushort ClusterDefaultStaticDataHelper(DataBuilder cluster)
	{
		ushort num = 0;
		foreach (DataBuilder field in cluster.Fields)
		{
			if (field.GetFlags() == 0)
			{
				num += (ushort)field.GetRXEStaticSizeInRam(num);
			}
			else if (field.IsCluster)
			{
				num += ClusterDefaultStaticDataHelper(field);
			}
		}
		return num;
	}

	private ushort GetDstocRecordCount()
	{
		ushort num = 0;
		foreach (DataBuilder global in _module.Globals)
		{
			if (global.IsArray)
			{
				num += 2;
			}
			else
			{
				num = ((!global.IsCluster) ? ((ushort)(num + 1)) : ((ushort)(num + ClusterRecordCountHelper(global))));
			}
		}
		return num;
	}

	private ushort ClusterRecordCountHelper(DataBuilder db)
	{
		ushort num = 1;
		foreach (DataBuilder field in db.Fields)
		{
			if (field.IsCluster)
			{
				num += ClusterRecordCountHelper(field);
			}
			else
			{
				num = ((!field.IsArray) ? ((ushort)(num + 1)) : ((ushort)(num + 2)));
			}
		}
		return num;
	}

	internal static void WriteUInt16ToStream(ushort value, MemoryStream stream)
	{
		byte[] bytes = BitConverter.GetBytes(value);
		stream.Write(bytes, 0, bytes.Length);
	}

	private void WriteDataSpace(MemoryStream stream, MemoryStream staticDataStream, List<DataBuilder> vars, ref ushort i, ref ushort nextOffset, ref ushort arrayIndex)
	{
		Dictionary<DataBuilder, ushort> dictionary = new Dictionary<DataBuilder, ushort>();
		foreach (DataBuilder var in vars)
		{
			_dsTocs[var] = i;
			stream.WriteByte((byte)var.GetRXEType());
			stream.WriteByte(var.GetFlags());
			int num = 0;
			if (var.IsArray)
			{
				nextOffset = (ushort)((nextOffset % 2 == 0) ? nextOffset : (nextOffset + (2 - nextOffset % 2)));
				num = nextOffset;
				dictionary[var] = arrayIndex;
				arrayIndex++;
				nextOffset += (ushort)var.GetRXEStaticSizeInRam(nextOffset);
			}
			else if (var.IsCluster)
			{
				num = var.Fields.Count;
			}
			else
			{
				int rXEStaticSizeInRam = var.GetRXEStaticSizeInRam(0);
				num = ((nextOffset % rXEStaticSizeInRam != 0 && rXEStaticSizeInRam > 1) ? (nextOffset + (rXEStaticSizeInRam - nextOffset % rXEStaticSizeInRam)) : nextOffset);
				nextOffset = (ushort)(num + rXEStaticSizeInRam);
			}
			var.SetTargetOffset(num, 0);
			byte[] bytes = BitConverter.GetBytes((ushort)var.TargetOffset);
			stream.Write(bytes, 0, bytes.Length);
			if (var.IsArray)
			{
				ushort nextOffset2 = 0;
				WriteDataSpace(stream, staticDataStream, var.Fields, ref i, ref nextOffset2, ref arrayIndex);
				DefaultStaticDataHelper(dictionary[var], staticDataStream);
			}
			if (var.IsCluster)
			{
				i++;
				nextOffset = (ushort)((nextOffset % 4 == 0) ? nextOffset : (nextOffset + (4 - nextOffset % 4)));
				WriteDataSpace(stream, staticDataStream, var.Fields, ref i, ref nextOffset, ref arrayIndex);
			}
			if (var.Value != null && !var.IsArray)
			{
				DefaultStaticDataHelper(var.Value, staticDataStream);
			}
			if (!var.IsCluster)
			{
				i++;
			}
		}
		_dynamicStart = (ushort)((nextOffset % 4 == 0) ? nextOffset : (nextOffset + (4 - nextOffset % 4)));
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM005:BranchVariableMustBeInRangeOfCondition", Justification = "TODO")]
	[SuppressMessage("Microsoft.Reliability", "CA2000:Disposeobjectsbeforelosingscope", Justification = "TODO")]
	private void WriteDynamicData(MemoryStream fileStream, MemoryStream staticDataStream)
	{
		ushort num = 0;
		ushort num2 = 1;
		ushort num3 = 1;
		ushort dynamicDataOffset = GetDynamicDataOffset();
		MemoryStream memoryStream = new MemoryStream();
		staticDataStream.WriteTo(fileStream);
		bool mayNeedPadding = false;
		foreach (DataBuilder global in _module.Globals)
		{
			if (global.IsArray && global.Value != null)
			{
				WriteArrayData(memoryStream, global, mayNeedPadding);
				mayNeedPadding = true;
			}
			else if (global.IsCluster)
			{
				ClusterWriteDynamicDataHelper(memoryStream, global, ref mayNeedPadding);
			}
		}
		List<DataBuilder> list = new List<DataBuilder>();
		foreach (DataBuilder global2 in _module.Globals)
		{
			if (global2.IsArray)
			{
				list.Add(global2);
			}
			else if (global2.IsCluster)
			{
				ClusterGetArrays(list, global2);
			}
		}
		foreach (DataBuilder item in list)
		{
			_ = item;
			num3++;
		}
		new DopeVector(dynamicDataOffset, 10, num3, ushort.MaxValue, ushort.MaxValue).WriteToStream(memoryStream);
		dynamicDataOffset = _dynamicStart;
		foreach (DataBuilder item2 in list)
		{
			int num4 = 0;
			if (item2.Value == null)
			{
				num = 0;
			}
			else if (item2.Value is int[] || item2.Value is uint[])
			{
				num = (ushort)((int[])item2.Value).Length;
				num4 = num * 4;
			}
			else if (item2.Value is double[])
			{
				num = (ushort)((double[])item2.Value).Length;
				num4 = num * 4;
			}
			else if (item2.Value is float[])
			{
				num = (ushort)((float[])item2.Value).Length;
				num4 = num * 4;
			}
			else if (item2.Value is short[] || item2.Value is ushort[])
			{
				num = (ushort)((short[])item2.Value).Length;
				num4 = num * 2;
			}
			else if (item2.Value is byte[] || item2.Value is sbyte[])
			{
				num = (ushort)((byte[])item2.Value).Length;
				num4 = num;
			}
			else if (item2.Value is bool[])
			{
				num = (ushort)((bool[])item2.Value).Length;
				num4 = num;
			}
			else
			{
				if (!(item2.Value is string))
				{
					throw new NotImplementedException();
				}
				char[] chars = ((string)item2.Value).ToCharArray();
				Encoding uTF = Encoding.UTF8;
				byte[] bytes = uTF.GetBytes(chars);
				num = (ushort)bytes.Length;
				num4 = num;
			}
			num2++;
			if (num2 >= num3)
			{
				num2 = 0;
			}
			dynamicDataOffset = (ushort)((dynamicDataOffset % 4 == 0) ? dynamicDataOffset : (dynamicDataOffset + (4 - dynamicDataOffset % 4)));
			LogicException.Assert(dynamicDataOffset % 4 == 0, "Bad Offset");
			DopeVector dopeVector;
			if (num > 0)
			{
				dopeVector = new DopeVector(dynamicDataOffset, (ushort)item2.Field(0).GetRXEStaticSizeInRam(dynamicDataOffset), num, 61374, num2);
			}
			else
			{
				ushort num5 = ushort.MaxValue;
				dopeVector = new DopeVector(num5, (ushort)item2.Field(0).GetRXEStaticSizeInRam(num5), num, 61374, num2);
			}
			dopeVector.WriteToStream(memoryStream);
			dynamicDataOffset += (ushort)num4;
		}
		memoryStream.WriteTo(fileStream);
		if (fileStream.Position % 2 != 0)
		{
			fileStream.WriteByte(byte.MaxValue);
		}
	}

	private void ClusterGetArrays(List<DataBuilder> list, DataBuilder db)
	{
		foreach (DataBuilder field in db.Fields)
		{
			if (field.IsArray)
			{
				list.Add(field);
			}
			else if (field.IsCluster)
			{
				ClusterGetArrays(list, field);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "mayNeedPadding", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void WriteArrayData(MemoryStream stream, DataBuilder db, bool mayNeedPadding)
	{
		object value = db.Value;
		_ = stream.Position;
		if (value is int[] || value is uint[])
		{
			int[] array = (int[])value;
			foreach (int value2 in array)
			{
				byte[] bytes = BitConverter.GetBytes(value2);
				stream.Write(bytes, 0, bytes.Length);
			}
		}
		else if (value is double[])
		{
			double[] array2 = (double[])value;
			foreach (double value3 in array2)
			{
				float value4 = Convert.ToSingle(value3);
				byte[] bytes2 = BitConverter.GetBytes(value4);
				stream.Write(bytes2, 0, bytes2.Length);
			}
		}
		else if (value is float[])
		{
			float[] array3 = (float[])value;
			foreach (float value5 in array3)
			{
				byte[] bytes3 = BitConverter.GetBytes(value5);
				stream.Write(bytes3, 0, bytes3.Length);
			}
		}
		else if (value is short[] || value is ushort[])
		{
			short[] array4 = (short[])value;
			foreach (short value6 in array4)
			{
				byte[] bytes4 = BitConverter.GetBytes(value6);
				stream.Write(bytes4, 0, bytes4.Length);
			}
		}
		else if (value is byte[] || value is sbyte[])
		{
			stream.Write((byte[])value, 0, ((byte[])value).Length);
		}
		else if (value is bool[])
		{
			bool[] array5 = (bool[])value;
			foreach (bool value7 in array5)
			{
				byte[] bytes5 = BitConverter.GetBytes(value7);
				stream.Write(bytes5, 0, bytes5.Length);
			}
		}
		else
		{
			if (!(value is string))
			{
				throw new NotImplementedException();
			}
			char[] chars = ((string)value).ToCharArray();
			Encoding uTF = Encoding.UTF8;
			byte[] bytes6 = uTF.GetBytes(chars);
			stream.Write(bytes6, 0, bytes6.Length);
		}
		while (stream.Position % 4 != 0)
		{
			stream.WriteByte(byte.MaxValue);
		}
	}

	private void ClusterWriteDynamicDataHelper(MemoryStream stream, DataBuilder db, ref bool mayNeedPadding)
	{
		foreach (DataBuilder field in db.Fields)
		{
			if (field.IsArray && field.Value != null)
			{
				WriteArrayData(stream, field, mayNeedPadding);
				mayNeedPadding = true;
			}
			else if (field.IsCluster)
			{
				ClusterWriteDynamicDataHelper(stream, field, ref mayNeedPadding);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void DefaultStaticDataHelper(object value, MemoryStream stream)
	{
		byte[] array = null;
		switch (Type.GetTypeCode(value.GetType()))
		{
		case TypeCode.Boolean:
			array = BitConverter.GetBytes((bool)value);
			break;
		case TypeCode.SByte:
			array = new byte[1] { (byte)(sbyte)value };
			break;
		case TypeCode.Byte:
			array = new byte[1] { (byte)value };
			break;
		case TypeCode.Int16:
			array = BitConverter.GetBytes(Convert.ToInt16(value, CultureInfo.InvariantCulture));
			break;
		case TypeCode.UInt16:
			array = BitConverter.GetBytes(Convert.ToUInt16(value, CultureInfo.InvariantCulture));
			break;
		case TypeCode.Int32:
			array = BitConverter.GetBytes(Convert.ToInt32(value, CultureInfo.InvariantCulture));
			break;
		case TypeCode.UInt32:
			array = BitConverter.GetBytes(Convert.ToUInt32(value, CultureInfo.InvariantCulture));
			break;
		case TypeCode.Single:
		case TypeCode.Double:
			array = BitConverter.GetBytes(Convert.ToSingle(value, CultureInfo.InvariantCulture));
			break;
		default:
			LogicException.ThrowLogicException("Unsupported constant data type.");
			break;
		}
		stream.Write(array, 0, array.Length);
	}
}

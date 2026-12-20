using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class ImmediateValueInstruction : Instruction
{
	private DataBuilder _db1;

	public DataBuilder Arg1 => _db1;

	public ushort Value { get; private set; }

	internal ImmediateValueInstruction(string opName, ushort value, DataBuilder db1)
		: base(opName)
	{
		_db1 = db1;
		Value = value;
	}

	public override object[] GetArgs()
	{
		return new object[1] { Arg1 };
	}

	public override Instruction Clone(Dictionary<object, object> copyMap)
	{
		DataBuilder db = (copyMap.ContainsKey(_db1) ? ((DataBuilder)copyMap[_db1]) : _db1);
		return new ImmediateValueInstruction(OpName, Value, db);
	}
}

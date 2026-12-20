using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class ClumpInstruction : Instruction
{
	public ClumpBuilder Clump { get; private set; }

	internal ClumpInstruction(string opName, ClumpBuilder clumpBuilder)
		: base(opName)
	{
		Clump = clumpBuilder;
	}

	public override object[] GetArgs()
	{
		return new object[1] { Clump };
	}

	public override Instruction Clone(Dictionary<object, object> copyMap)
	{
		ClumpBuilder clumpBuilder = (copyMap.ContainsKey(Clump) ? ((ClumpBuilder)copyMap[Clump]) : Clump);
		return new ClumpInstruction(OpName, clumpBuilder);
	}
}

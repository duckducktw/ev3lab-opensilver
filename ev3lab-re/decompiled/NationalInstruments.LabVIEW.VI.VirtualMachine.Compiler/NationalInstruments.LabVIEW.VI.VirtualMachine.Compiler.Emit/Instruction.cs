using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class Instruction
{
	public string OpName { get; set; }

	public int TargetAddress { get; set; }

	internal Instruction(string OpName)
	{
		this.OpName = OpName;
		TargetAddress = -1;
	}

	public virtual object[] GetArgs()
	{
		return new object[0];
	}

	public virtual Instruction Clone(Dictionary<object, object> copyMap)
	{
		return new Instruction(OpName);
	}
}

using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class ConditionalInstruction : Instruction
{
	public ConditionCode ConditionCode { get; private set; }

	internal ConditionalInstruction(string opName, ConditionCode cc)
		: base(opName)
	{
		ConditionCode = cc;
	}

	public override Instruction Clone(Dictionary<object, object> copyMap)
	{
		return new ConditionalInstruction(OpName, ConditionCode);
	}
}

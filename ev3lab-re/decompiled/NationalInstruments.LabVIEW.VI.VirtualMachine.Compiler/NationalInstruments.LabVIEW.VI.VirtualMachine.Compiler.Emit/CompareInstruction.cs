using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

public class CompareInstruction : ConditionalInstruction
{
	public DataBuilder Operand1 { get; private set; }

	public DataBuilder Operand2 { get; private set; }

	public DataBuilder CompareResult { get; private set; }

	internal CompareInstruction(string opName, ConditionCode cc, DataBuilder operand1, DataBuilder operand2, DataBuilder compareResult)
		: base(opName, cc)
	{
		Operand1 = operand1;
		Operand2 = operand2;
		CompareResult = compareResult;
	}

	public override object[] GetArgs()
	{
		return new object[4] { ConditionCode, Operand1, Operand2, CompareResult };
	}

	public override Instruction Clone(Dictionary<object, object> copyMap)
	{
		DataBuilder operand = (copyMap.ContainsKey(Operand1) ? ((DataBuilder)copyMap[Operand1]) : Operand1);
		DataBuilder operand2 = ((Operand2 != null && copyMap.ContainsKey(Operand2)) ? ((DataBuilder)copyMap[Operand2]) : Operand2);
		DataBuilder compareResult = (copyMap.ContainsKey(CompareResult) ? ((DataBuilder)copyMap[CompareResult]) : CompareResult);
		return new CompareInstruction(OpName, ConditionCode, operand, operand2, compareResult);
	}
}

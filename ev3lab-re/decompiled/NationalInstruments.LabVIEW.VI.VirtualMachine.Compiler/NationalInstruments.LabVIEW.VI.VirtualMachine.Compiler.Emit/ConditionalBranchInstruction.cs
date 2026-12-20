using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ConditionalBranchInstruction : ConditionalInstruction
{
	public Label Label { get; private set; }

	public DataBuilder CompareOperand1 { get; private set; }

	public DataBuilder CompareOperand2 { get; private set; }

	internal ConditionalBranchInstruction(string opName, ConditionCode cc, Label label, DataBuilder arg1, DataBuilder arg2)
		: base(opName, cc)
	{
		Label = label;
		CompareOperand1 = arg1;
		CompareOperand2 = arg2;
	}

	public override object[] GetArgs()
	{
		object[] array = null;
		if (CompareOperand2 == null)
		{
			return new object[3] { ConditionCode, Label, CompareOperand1 };
		}
		return new object[4] { ConditionCode, Label, CompareOperand1, CompareOperand2 };
	}

	public override Instruction Clone(Dictionary<object, object> copyMap)
	{
		Label label = (Label)copyMap[Label];
		DataBuilder arg = (copyMap.ContainsKey(CompareOperand1) ? ((DataBuilder)copyMap[CompareOperand1]) : CompareOperand1);
		DataBuilder arg2 = ((CompareOperand2 != null && copyMap.ContainsKey(CompareOperand2)) ? ((DataBuilder)copyMap[CompareOperand2]) : CompareOperand2);
		return new ConditionalBranchInstruction(OpName, ConditionCode, label, arg, arg2);
	}
}

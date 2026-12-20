using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class BranchInstruction : Instruction
{
	public Label Label { get; private set; }

	internal BranchInstruction(string opName, Label label)
		: base(opName)
	{
		Label = label;
	}

	public override object[] GetArgs()
	{
		return new object[1] { Label };
	}

	public override Instruction Clone(Dictionary<object, object> copyMap)
	{
		return new BranchInstruction(OpName, (Label)copyMap[Label]);
	}
}

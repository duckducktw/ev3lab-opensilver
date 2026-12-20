using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.PBrick;

public class Instruction
{
	public PBrickOpCode OpCode { get; set; }

	public int InstructionSize { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public List<PolyArgument> Parameters { get; set; }

	public int Address { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "opcode", Justification = "TODO")]
	public Instruction(PBrickOpCode opcode, int position)
	{
		Parameters = new List<PolyArgument>();
		OpCode = opcode;
		Address = position;
	}
}

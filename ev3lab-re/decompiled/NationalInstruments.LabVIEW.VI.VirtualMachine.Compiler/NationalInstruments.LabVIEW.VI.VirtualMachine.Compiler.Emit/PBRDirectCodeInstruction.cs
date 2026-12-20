using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "PBR", Justification = "TODO")]
public class PBRDirectCodeInstruction : Instruction
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<object> Arguments { get; private set; }

	internal PBrickOpCode OpCode { get; private set; }

	internal PBRDirectCodeInstruction(PBrickOpCode opCode, List<object> arguments)
		: base("PBR Direct opCode Instruction")
	{
		Arguments = arguments;
		OpCode = opCode;
	}

	public override object[] GetArgs()
	{
		return Arguments.ToArray();
	}

	public override Instruction Clone(Dictionary<object, object> copyMap)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public sealed class PBrickOpCodeId : Attribute
{
	public PBrickOpCode Value { get; private set; }

	public PBrickOpCodeId(PBrickOpCode value)
	{
		Value = value;
	}
}

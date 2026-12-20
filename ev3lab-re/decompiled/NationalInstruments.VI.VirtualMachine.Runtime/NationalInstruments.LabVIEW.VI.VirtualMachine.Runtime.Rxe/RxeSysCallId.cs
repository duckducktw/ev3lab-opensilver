using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public sealed class RxeSysCallId : Attribute
{
	public RxeSysCall Value { get; private set; }

	public RxeSysCallId(RxeSysCall value)
	{
		Value = value;
	}
}

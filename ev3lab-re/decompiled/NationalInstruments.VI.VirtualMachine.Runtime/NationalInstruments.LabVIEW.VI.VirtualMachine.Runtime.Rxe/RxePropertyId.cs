using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Rxe", Justification = "TODO")]
[SuppressMessage("Microsoft.Design", "CA1019:DefineAccessorsForAttributeArguments", Justification = "Oneexists")]
[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public sealed class RxePropertyId : Attribute
{
	public short Value { get; private set; }

	public RxePropertyId(RxeInPropertyId value)
	{
		Value = (short)value;
	}

	public RxePropertyId(RxeOutPropertyId value)
	{
		Value = (short)value;
	}
}

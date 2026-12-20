using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

[SuppressMessage("Microsoft.Usage", "CA2217:DoNotMarkEnumsWithFlags", Justification = "TODO")]
[Flags]
[SuppressMessage("Microsoft.Design", "CA1028:EnumStorageShouldBeInt32", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
public enum ArgEncoding : byte
{
	TypeEnumMask = 0x60,
	MicroValueMask = 0x1F,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multibyte", Justification = "TODO")]
	MultibyteMask = 0x80,
	InlineData = 0,
	LocalRef = 0x20,
	GlobalRef = 0x40,
	Extension1 = MultibyteMask | GlobalRef,
	Extension2 = TypeEnumMask | MultibyteMask
}

using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
[Flags]
[SuppressMessage("Microsoft.Design", "CA1028:EnumStorageShouldBeInt32", Justification = "TODO")]
public enum LeadByte : byte
{
	Zero = 0,
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flag", Justification = "TODO")]
	LongFormatFlag = 0x80,
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flag", Justification = "TODO")]
	VariableFlag = 0x40,
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flag", Justification = "TODO")]
	GlobalVariableFlag = 0x20,
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flag", Justification = "TODO")]
	NegativeConstantFlag = GlobalVariableFlag,
	ShortValueMask = 0x1F,
	ShortValueNegativeBitsMask = LongFormatFlag | VariableFlag | GlobalVariableFlag,
	BytesToFollowMask = 3,
	NullTerminatedStringToFollow = 0,
	OneByteFollows = 1,
	TwoBytesFollow = 2,
	FourBytesFollow = 3
}

using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

[SuppressMessage("Microsoft.Design", "CA1028:EnumStorageShouldBeInt32", Justification = "TODO")]
public enum TypePrim : byte
{
	Void = 0,
	Int8 = 1,
	UInt8 = 2,
	Int16 = 3,
	UInt16 = Int16,
	Int32 = 5,
	UInt32 = 6,
	Int64 = 7,
	UInt64 = 8,
	Float32 = 11,
	Float64 = 12,
	AsciiString = 13,
	UnicodeString = 14,
	Object = 15,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
	ViRef = 16,
	ClusterPrefix = 26,
	ArrayPrefix = 27,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Param", Justification = "TODO")]
	ParamListPrefix = 29,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "PreFix", Justification = "TODO")]
	BlockRamPreFix = 31
}

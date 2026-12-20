using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

[SuppressMessage("Microsoft.Design", "CA1028:EnumStorageShouldBeInt32", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Inlined", Justification = "TODO")]
public enum ArgInlinedDataSize : byte
{
	OneByte,
	TwoBytes,
	FourBytes,
	EightBytes,
	SixteenBytes,
	FlatBufferOfBytes
}

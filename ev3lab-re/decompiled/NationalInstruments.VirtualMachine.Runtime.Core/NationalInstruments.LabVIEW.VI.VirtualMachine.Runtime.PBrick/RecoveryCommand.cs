using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

[SuppressMessage("Microsoft.Design", "CA1028:EnumStorageShouldBeInt32", Justification = "This enum represents opCodes that are 1 byte by definition.")]
public enum RecoveryCommand : byte
{
	None = 0,
	BeginDownloadWithErase = 240,
	BeginDownload = 241,
	DownloadData = 242,
	ChipErase = 243,
	StartApp = 244,
	GetChecksum = 245,
	GetVersion = 246
}

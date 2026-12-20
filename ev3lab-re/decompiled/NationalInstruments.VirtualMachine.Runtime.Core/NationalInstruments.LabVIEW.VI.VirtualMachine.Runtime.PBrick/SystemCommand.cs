using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

[SuppressMessage("Microsoft.Design", "CA1028:EnumStorageShouldBeInt32", Justification = "This enum represents command codes that are 1 byte by definition.")]
public enum SystemCommand : byte
{
	IllegalCommand = 0,
	FileDownloadHeader = 146,
	FileDownloadBlock = 147,
	BeginUpload = 148,
	ContinueUpload = 149,
	BeginGetFile = 150,
	ContinueGetFile = 151,
	CloseHandle = 152,
	ListFiles = 153,
	ContinueListFiles = 154,
	DeleteFile = 156,
	BluetoothPin = 159,
	EnterFirmwareUpdate = 160
}

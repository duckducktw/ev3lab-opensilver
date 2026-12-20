using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

[SuppressMessage("Microsoft.Design", "CA1028:EnumStorageShouldBeInt32", Justification = "This enum represents opCodes that are 1 byte by definition.")]
public enum FileHandlingStatus : byte
{
	Success,
	UnknownHandle,
	HandleNotReady,
	CorruptFile,
	NoHandlesAvailable,
	NoPermission,
	IllegalPath,
	FileExits,
	EndOfFile,
	SizeError,
	UnknownError
}

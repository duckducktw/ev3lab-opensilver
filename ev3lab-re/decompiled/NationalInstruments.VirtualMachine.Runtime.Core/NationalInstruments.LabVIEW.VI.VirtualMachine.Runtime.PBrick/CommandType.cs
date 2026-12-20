using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

[SuppressMessage("Microsoft.Design", "CA1028:EnumStorageShouldBeInt32", Justification = "This enum represents command codes that are 1 byte by definition.")]
public enum CommandType : byte
{
	DirectWithReply = 0,
	SystemWithReply = 1,
	DirectCommandResponse = 2,
	SystemCommandResponse = 3,
	DirectCommandResponseError = 4,
	SystemCommandResponseError = 5,
	DirectNoReply = 128,
	SystemNoReply = 129
}

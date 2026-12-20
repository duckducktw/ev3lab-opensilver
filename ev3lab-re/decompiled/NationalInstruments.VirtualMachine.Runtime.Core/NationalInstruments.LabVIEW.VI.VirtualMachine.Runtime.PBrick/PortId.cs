using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

public enum PortId
{
	None = 0,
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flag", Justification = "TODO")]
	OutputFlag = 256,
	OutputA = 272,
	OutputB = 273,
	OutputC = 274,
	OutputD = 275,
	AllOutputs = 287,
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flag", Justification = "TODO")]
	InputFlag = 512,
	InputOne = InputFlag,
	InputTwo = 513,
	InputThree = 514,
	InputFour = 515,
	LayerMask = 16711680
}

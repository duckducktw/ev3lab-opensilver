using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.BrickServerShared;

public class AddRemovePortHardwareRequest : BrickServerRequest
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public string PortID { get; set; }

	public string InputHardware { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flag", Justification = "TODO")]
	public bool AddHardwareFlag { get; set; }

	public sbyte Mode { get; set; }

	public byte DatasetIndex { get; set; }
}

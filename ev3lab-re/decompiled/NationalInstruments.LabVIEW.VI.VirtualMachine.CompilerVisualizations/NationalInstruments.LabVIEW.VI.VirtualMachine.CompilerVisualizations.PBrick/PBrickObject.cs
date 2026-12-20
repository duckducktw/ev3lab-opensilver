using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.PBrick;

public class PBrickObject
{
	public int OffsetToInstructions { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public short OwnerObjectID { get; set; }

	public byte TriggerCount { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Num", Justification = "TODO")]
	public byte NumParameters { get; set; }

	public int LocalBytes { get; set; }
}

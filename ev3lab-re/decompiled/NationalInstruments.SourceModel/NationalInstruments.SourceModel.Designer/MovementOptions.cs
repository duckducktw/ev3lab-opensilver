using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

public class MovementOptions
{
	public MovementDirection MovementDirection { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Reparenting", Justification = "TODO")]
	public bool AllowInteractiveReparenting { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Reparenting", Justification = "TODO")]
	public bool AllowManualReparenting { get; set; }

	public MovementOptions()
	{
		MovementDirection = MovementDirection.Any;
		AllowInteractiveReparenting = true;
		AllowManualReparenting = true;
	}
}

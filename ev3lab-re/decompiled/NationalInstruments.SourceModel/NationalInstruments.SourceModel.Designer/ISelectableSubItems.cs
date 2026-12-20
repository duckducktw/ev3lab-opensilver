using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Core;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SubItems", Justification = "TODO")]
public interface ISelectableSubItems : ISelectableItem
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Reparentable", Justification = "TODO")]
	bool Reparentable { get; }

	bool RubberBandSelect(Rect testRect);

	void BeginMakeSpace(UIPosition startPosition, MovementDirection direction);

	void EndMakeSpace();

	void MoveDelta(double deltaX, double deltaY, bool round);

	bool MoveSelectedLeft();

	bool MoveSelectedRight();

	bool MoveSelectedUp();

	bool MoveSelectedDown();
}

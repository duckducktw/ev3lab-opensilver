using System.Windows.Controls;

namespace NationalInstruments.Controls.Internal;

internal interface IGraphScrollBarInteractorTarget
{
	GraphScrollBarVisibility HorizontalScrollBarVisibility { get; }

	GraphScrollBarVisibility VerticalScrollBarVisibility { get; }

	RelativePosition HorizontalScrollBarPosition { get; }

	RelativePosition VerticalScrollBarPosition { get; }

	void AddBar(IGraphScrollBar bar, Orientation orientation, RelativePosition position);

	void RemoveBar(IGraphScrollBar bar, Orientation orientation, RelativePosition position);

	void Pan(double xFactor, double yFactor);
}

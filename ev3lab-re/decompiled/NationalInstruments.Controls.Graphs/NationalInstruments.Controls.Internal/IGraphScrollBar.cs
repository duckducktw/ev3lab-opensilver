using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace NationalInstruments.Controls.Internal;

internal interface IGraphScrollBar
{
	ScrollBar Bar { get; }

	Orientation Orientation { get; }

	double Value { get; set; }

	double ViewportSize { get; set; }

	double SmallChange { get; set; }

	double LargeChange { get; set; }

	bool IsBarVisible { get; set; }

	bool IsThumbVisible { get; set; }

	object Tag { get; set; }
}

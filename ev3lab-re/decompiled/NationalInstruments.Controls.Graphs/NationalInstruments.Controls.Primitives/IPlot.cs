using System.Windows;

namespace NationalInstruments.Controls.Primitives;

public interface IPlot
{
	int Index { get; }

	object Label { get; set; }

	DataTemplate LabelTemplate { get; set; }

	Visibility Visibility { get; set; }

	bool AdjustHorizontalScale { get; }

	bool AdjustVerticalScale { get; }

	double DataInterval { get; set; }
}

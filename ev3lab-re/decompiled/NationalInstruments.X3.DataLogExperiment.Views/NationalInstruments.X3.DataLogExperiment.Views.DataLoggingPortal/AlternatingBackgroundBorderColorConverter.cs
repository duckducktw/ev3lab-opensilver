using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class AlternatingBackgroundBorderColorConverter : AlternatingValueConverter<Border, Brush>
{
	protected override void SetValue(Border border, Brush brush)
	{
		border.Background = brush;
	}
}

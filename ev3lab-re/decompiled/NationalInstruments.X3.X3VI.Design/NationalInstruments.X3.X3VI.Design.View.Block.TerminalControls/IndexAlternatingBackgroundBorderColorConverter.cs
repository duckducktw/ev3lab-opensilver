using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public class IndexAlternatingBackgroundBorderColorConverter : IValueConverter
{
	public Brush Normal { get; set; }

	public Brush Alternating { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			int num = (int)value;
			if (num % 2 == 0)
			{
				return Alternating;
			}
		}
		return Normal;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

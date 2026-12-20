using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.Controls.Converters;

public class ArcSweepToMidGapOffsetConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double? num = value as double?;
		if (num.HasValue)
		{
			double num2;
			for (num2 = Math.Abs(num.Value); num2 > 360.0; num2 -= 360.0)
			{
			}
			return 180.0 / num2 + 0.5;
		}
		return 0.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double? num = value as double?;
		if (num.HasValue)
		{
			return 180.0 / (num.Value - 0.5);
		}
		return 0.0;
	}
}

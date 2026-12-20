using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.Controls.Converters;

public class AngleToRelativeAngleConverter : IValueConverter
{
	public bool IsNegated { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double? num = value as double?;
		if (num.HasValue)
		{
			double num2 = num.Value / 360.0;
			if (IsNegated)
			{
				num2 *= -1.0;
			}
			return num2;
		}
		return 0.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double? num = value as double?;
		if (num.HasValue)
		{
			double num2 = num.Value * 360.0;
			if (IsNegated)
			{
				num2 *= -1.0;
			}
			return num2;
		}
		return 0.0;
	}
}

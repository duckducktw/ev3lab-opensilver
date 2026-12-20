using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.LabVIEW.VI.Design;

[ValueConversion(typeof(bool), typeof(double))]
public class BooleanToTransparencyOverlayPercentageConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool? flag = value as bool?;
		if (flag.HasValue)
		{
			if (flag.Value)
			{
				return 0.5;
			}
			return 0.0;
		}
		return 0.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

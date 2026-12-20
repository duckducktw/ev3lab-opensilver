using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.LabVIEW.VI.Design;

public class CallIndexToCanvasTopConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		int? num2 = value as int?;
		if (num2.HasValue)
		{
			num = num2.Value * 14;
		}
		return (object)new Thickness(0.0, num, 0.0, 0.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Thickness value2 = (Thickness)value;
		return (int)(value2.Top / 14.0);
	}
}

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View;

public class TabCountToMarginConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (value is int)
		{
			return (object)new Thickness((double)((int)value * 13), 0.0, 0.0, 0.0);
		}
		return (object)new Thickness(0.0, 0.0, 0.0, 0.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

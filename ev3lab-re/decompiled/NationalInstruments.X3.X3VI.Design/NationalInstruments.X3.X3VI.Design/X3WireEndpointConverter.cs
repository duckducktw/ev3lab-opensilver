using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design;

public class X3WireEndpointConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Point val = (Point)value;
		return (object)new Thickness(0.0 - val.X, 0.0 - val.Y, 0.0, 0.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

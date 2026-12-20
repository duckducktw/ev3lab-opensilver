using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class BooleanToRowHeight2 : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (value is bool && (bool)value)
		{
			return (object)new GridLength(1.0, (GridUnitType)2);
		}
		return (object)new GridLength(0.0, (GridUnitType)1);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

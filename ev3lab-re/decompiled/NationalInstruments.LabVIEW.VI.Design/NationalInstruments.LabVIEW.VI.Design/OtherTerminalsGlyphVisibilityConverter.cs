using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.LabVIEW.VI.Design;

public class OtherTerminalsGlyphVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			int num = (int)value;
			if (num > 1)
			{
				return (object)(Visibility)0;
			}
		}
		return (object)(Visibility)1;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

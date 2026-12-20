using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public class GreaterThanParamToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is int && parameter is string)
		{
			int num = int.Parse((string)parameter, CultureInfo.InvariantCulture);
			if ((int)value > num)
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

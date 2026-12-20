using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.LabVIEW.VI.Design;

public class EventToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((bool)value)
		{
			return (object)(Visibility)1;
		}
		return (object)(Visibility)0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		Visibility val = (Visibility)value;
		if ((int)val == 1)
		{
			return true;
		}
		return false;
	}
}

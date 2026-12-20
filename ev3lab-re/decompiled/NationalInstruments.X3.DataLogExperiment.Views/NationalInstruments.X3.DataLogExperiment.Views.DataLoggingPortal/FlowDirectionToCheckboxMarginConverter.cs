using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class FlowDirectionToCheckboxMarginConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (value is FlowDirection && (int)(FlowDirection)value == 1)
		{
			return (object)new Thickness(0.0, 5.0, 6.0, 4.0);
		}
		return (object)new Thickness(0.0, 5.0, 2.0, 4.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

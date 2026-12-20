using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ParameterUsageToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			DataItemUsage dataItemUsage = (DataItemUsage)value;
			if ((dataItemUsage & DataItemUsage.Binding) == DataItemUsage.Binding)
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

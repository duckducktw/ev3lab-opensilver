using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class SelectUnselectTooltipConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool && (bool)value)
		{
			return GeneralEditor.TooltipUnselect;
		}
		return GeneralEditor.TooltipSelect;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

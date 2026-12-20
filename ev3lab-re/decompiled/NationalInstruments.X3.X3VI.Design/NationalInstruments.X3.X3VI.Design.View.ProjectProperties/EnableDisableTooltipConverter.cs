using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.X3VI.Design.View.ProjectProperties;

public class EnableDisableTooltipConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool && (bool)value)
		{
			return GeneralEditor.TooltipDisable;
		}
		return GeneralEditor.TooltipEnable;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

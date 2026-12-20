using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.LabVIEW.FrontPanelRuntime;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ExpressionPropertyValueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((object)targetType == typeof(string) && value != null)
		{
			return FrontPanelRunTimeSupport.XamlUnescapeChars(value.ToString());
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}
}

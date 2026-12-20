using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ConcatenateToTextConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((bool)value)
		{
			return "Set Build Array";
		}
		return "Set Concatenate Inputs";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

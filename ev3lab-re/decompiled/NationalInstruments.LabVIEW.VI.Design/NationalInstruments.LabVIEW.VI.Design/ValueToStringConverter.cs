using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.LabVIEW.CoreRuntime;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ValueToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Diagnostics.DataToDisplayString(value, 100);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

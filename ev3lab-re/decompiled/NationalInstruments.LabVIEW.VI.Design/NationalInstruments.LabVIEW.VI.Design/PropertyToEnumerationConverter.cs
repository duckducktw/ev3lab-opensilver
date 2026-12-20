using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.LabVIEW.VI.Design;

public class PropertyToEnumerationConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		List<object> list = new List<object>();
		list.Add(value);
		return list;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

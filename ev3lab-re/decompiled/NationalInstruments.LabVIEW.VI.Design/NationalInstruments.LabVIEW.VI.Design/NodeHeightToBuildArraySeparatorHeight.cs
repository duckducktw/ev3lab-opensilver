using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.LabVIEW.VI.Design;

public class NodeHeightToBuildArraySeparatorHeight : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (double)value - 4.0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class FileSelectorFileTypeToMarginConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		int? num = value as int?;
		if (num.HasValue)
		{
			return (object)new Thickness((double)(2 + 12 * num).Value, 0.0, 0.0, 0.0);
		}
		return (object)new Thickness(2.0, 0.0, 0.0, 0.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

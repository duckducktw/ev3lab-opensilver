using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.Core.ValueConverters;

[ValueConversion(typeof(Uri), typeof(string))]
public class UriToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		Uri uri = value as Uri;
		if (uri != null)
		{
			return uri.AbsoluteUri;
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.Web.Projects;

public class DateTimeToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		DateTime? dateTime = value as DateTime?;
		if (dateTime.HasValue)
		{
			if (dateTime.Value.Kind != DateTimeKind.Utc)
			{
				return dateTime.Value.ToString();
			}
			return dateTime.Value.ToLocalTime().ToString();
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

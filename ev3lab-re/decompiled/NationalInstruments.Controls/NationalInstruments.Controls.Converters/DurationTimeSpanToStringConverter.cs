using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Converters;

public class DurationTimeSpanToStringConverter : IValueConverter
{
	private const string MinutesSeconds = "mm\\:ss";

	private const string NegativeMinutesSeconds = "-mm\\:ss";

	private static bool TryGetTimeSpan(object value, out TimeSpan timespan)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (value is Duration val)
		{
			if (val.HasTimeSpan)
			{
				timespan = val.TimeSpan;
			}
			else
			{
				timespan = TimeSpan.Zero;
			}
			return true;
		}
		if (value is TimeSpan)
		{
			timespan = (TimeSpan)value;
			return true;
		}
		timespan = default;
		return false;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		value.GuardParam("value").Satisfies(TryGetTimeSpan(value, out var timespan), "Could not convert {0} to a {1}.", value, typeof(TimeSpan));
		bool flag = Math.Abs(timespan.TotalHours) >= 1.0;
		string text;
		if (timespan < TimeSpan.Zero)
		{
			text = (flag ? "g" : "-mm\\:ss");
		}
		else
		{
			text = (flag ? "g" : "mm\\:ss");
		}
		return timespan.ToString(text, culture);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return DependencyProperty.UnsetValue;
	}
}

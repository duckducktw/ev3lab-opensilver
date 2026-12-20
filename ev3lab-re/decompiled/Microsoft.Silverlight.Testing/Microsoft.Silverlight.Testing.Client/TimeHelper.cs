using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Silverlight.Testing.Client;

internal static class TimeHelper
{
	public static string ElapsedReadableTime(DateTime start, DateTime finish)
	{
		TimeSpan ts = new TimeSpan(finish.Ticks - start.Ticks);
		return ElapsedReadableTime(ts);
	}

	public static string ElapsedReadableTime(TimeSpan ts)
	{
		List<string> list = new List<string>();
		if (ts.Milliseconds > 0 && ts.Days == 0 && ts.Hours == 0 && ts.Minutes == 0)
		{
			list.Add(ts.Milliseconds.ToString(CultureInfo.CurrentCulture) + " ms");
		}
		if (ts.Seconds > 0 && ts.Days == 0 && ts.Hours == 0)
		{
			list.Add(ts.Seconds.ToString(CultureInfo.CurrentCulture) + " second".Plural(ts.Seconds));
		}
		if (ts.Minutes > 0)
		{
			list.Add(ts.Minutes.ToString(CultureInfo.CurrentCulture) + " minute".Plural(ts.Minutes));
		}
		if (ts.Hours > 0)
		{
			list.Add(ts.Hours.ToString(CultureInfo.CurrentCulture) + " hour".Plural(ts.Hours));
		}
		if (ts.Days > 0)
		{
			list.Add(ts.Days.ToString(CultureInfo.CurrentCulture) + " day".Plural(ts.Days));
		}
		list.Reverse();
		return string.Join(" ", list.ToArray());
	}

	private static string Plural(this string value, int number)
	{
		if (number == 1)
		{
			return value;
		}
		return value + "s";
	}
}

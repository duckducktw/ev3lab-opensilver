using System;
using System.Globalization;
using System.Xml;

namespace Newtonsoft.Json.Utilities;

internal static class DateTimeUtils
{
	public static string GetUtcOffsetText(this DateTime d)
	{
		TimeSpan utcOffset = d.GetUtcOffset();
		return utcOffset.Hours.ToString("+00;-00", CultureInfo.InvariantCulture) + ":" + utcOffset.Minutes.ToString("00;00", CultureInfo.InvariantCulture);
	}

	public static TimeSpan GetUtcOffset(this DateTime d)
	{
		return TimeZoneInfo.Local.GetUtcOffset(d);
	}

	public static XmlDateTimeSerializationMode ToSerializationMode(DateTimeKind kind)
	{
		return kind switch
		{
			DateTimeKind.Local => XmlDateTimeSerializationMode.Local, 
			DateTimeKind.Unspecified => XmlDateTimeSerializationMode.Unspecified, 
			DateTimeKind.Utc => XmlDateTimeSerializationMode.Utc, 
			_ => throw MiscellaneousUtils.CreateArgumentOutOfRangeException("kind", kind, "Unexpected DateTimeKind value."), 
		};
	}
}

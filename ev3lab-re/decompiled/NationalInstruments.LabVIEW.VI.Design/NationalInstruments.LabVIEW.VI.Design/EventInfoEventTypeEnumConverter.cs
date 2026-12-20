using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.LabVIEW.FrontPanelRuntime;

namespace NationalInstruments.LabVIEW.VI.Design;

public class EventInfoEventTypeEnumConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		EventInfoEventType eventInfoEventType = (EventInfoEventType)value;
		return (int)(eventInfoEventType - 1);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = (int)value;
		return (EventInfoEventType)(num + 1);
	}
}

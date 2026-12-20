using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.LabVIEW.FrontPanelRuntime;

namespace NationalInstruments.LabVIEW.VI.Design;

public class EventInfoActionTypeEnumConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		EventInfoActionType eventInfoActionType = (EventInfoActionType)value;
		return (int)eventInfoActionType;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = (int)value;
		return (EventInfoActionType)num;
	}
}

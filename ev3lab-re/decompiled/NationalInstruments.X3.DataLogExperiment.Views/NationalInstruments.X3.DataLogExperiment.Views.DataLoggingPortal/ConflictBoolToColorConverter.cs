using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class ConflictBoolToColorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		if (!(bool)value)
		{
			return (object)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)51, (byte)51, (byte)51));
		}
		return (object)new SolidColorBrush(Colors.Red);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}

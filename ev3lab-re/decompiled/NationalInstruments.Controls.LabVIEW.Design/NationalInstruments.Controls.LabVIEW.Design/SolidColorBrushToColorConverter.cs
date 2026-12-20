using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class SolidColorBrushToColorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		return (object)new SolidColorBrush((Color)value);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush val = (SolidColorBrush)((value is SolidColorBrush) ? value : null);
		return (val != null) ? val.Color : Colors.Transparent;
	}
}

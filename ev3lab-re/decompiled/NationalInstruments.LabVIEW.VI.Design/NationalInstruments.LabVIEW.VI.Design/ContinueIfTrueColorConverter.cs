using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ContinueIfTrueColorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush val = new SolidColorBrush(Colors.Red);
		if ((bool)value)
		{
			val.Color = Colors.Green;
		}
		return val;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class SelectedDatasetPropertiesGridBorderConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		if (value is bool && (bool)value)
		{
			return (object)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)1, (byte)149, (byte)254));
		}
		return (object)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)166, (byte)166, (byte)166));
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

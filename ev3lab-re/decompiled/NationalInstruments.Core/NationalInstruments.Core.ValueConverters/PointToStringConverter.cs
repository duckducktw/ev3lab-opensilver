using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.Core.ValueConverters;

public class PointToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Point? val = value as Point?;
		if (val.HasValue)
		{
			Point value2 = val.Value;
			string text = value2.X.ToString("F2", CultureInfo.InvariantCulture);
			Point value3 = val.Value;
			return text + ", " + value3.Y.ToString("F2", CultureInfo.InvariantCulture);
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class GridLengthToUIStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (value is GridLength val)
		{
			if ((int)val.GridUnitType == 2)
			{
				return val.Value.ToString("g2", CultureInfo.CurrentCulture) + "*";
			}
			if ((int)val.GridUnitType == 0)
			{
				return ((object)val/*cast due to constrained. prefix*/).ToString();
			}
			return val.Value.ToString("g2", CultureInfo.CurrentCulture);
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.X3VI.Design.View;

[ValueConversion(typeof(int), typeof(string))]
public class BytesInIntToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return string.Empty;
		}
		double num = -1.0;
		if (value is int)
		{
			num = (int)value;
		}
		else if (value is long)
		{
			num = (long)value;
		}
		if (num > 0.0)
		{
			if (num > 1023.0)
			{
				num /= 1024.0;
				if (num > 1024.0)
				{
					num /= 1024.0;
					if (num > 1024.0)
					{
						num /= 1024.0;
						return (int)Math.Ceiling(num) + " " + NationalInstruments.X3.Localization.DeviceManager.GigaByteAbbreviation;
					}
					return (int)Math.Ceiling(num) + " " + NationalInstruments.X3.Localization.DeviceManager.MegaByteAbbreviation;
				}
				return (int)Math.Ceiling(num) + " " + NationalInstruments.X3.Localization.DeviceManager.KiloByteAbbreviation;
			}
			return (int)Math.Ceiling(num) + " " + NationalInstruments.X3.Localization.DeviceManager.ByteAbbreviation;
		}
		return "0 " + NationalInstruments.X3.Localization.DeviceManager.ByteAbbreviation;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

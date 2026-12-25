using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class VolumeToImage : IValueConverter
{
	private static Uri volume000 = new Uri("Resources/vol000.png", UriKind.Relative);

	private static Uri volume025 = new Uri("Resources/vol025.png", UriKind.Relative);

	private static Uri volume050 = new Uri("Resources/vol050.png", UriKind.Relative);

	private static Uri volume075 = new Uri("Resources/vol075.png", UriKind.Relative);

	private static Uri volume100 = new Uri("Resources/vol100.png", UriKind.Relative);

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		double num = (double)value;
		if (num == 0.0)
		{
			return volume000;
		}
		if (num < 0.25)
		{
			return volume025;
		}
		if (num < 0.5)
		{
			return volume050;
		}
		if (num < 0.75)
		{
			return volume075;
		}
		return volume100;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((Uri)value == volume100)
		{
			return 1;
		}
		if ((Uri)value == volume075)
		{
			return 0.75;
		}
		if ((Uri)value == volume050)
		{
			return 0.5;
		}
		if ((Uri)value == volume025)
		{
			return 0.25;
		}
		return 0;
	}
}

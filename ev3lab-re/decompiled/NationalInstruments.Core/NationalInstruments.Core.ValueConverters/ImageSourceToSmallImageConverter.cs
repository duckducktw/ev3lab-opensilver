using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.Core.ValueConverters;

[ValueConversion(typeof(ImageSource), typeof(Image))]
public class ImageSourceToSmallImageConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		ImageSource val = (ImageSource)((value is ImageSource) ? value : null);
		if (val != null)
		{
			Image val2 = new Image();
			val2.Source = val;
			((FrameworkElement)val2).Width = 16.0;
			((FrameworkElement)val2).Height = 16.0;
			return val2;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

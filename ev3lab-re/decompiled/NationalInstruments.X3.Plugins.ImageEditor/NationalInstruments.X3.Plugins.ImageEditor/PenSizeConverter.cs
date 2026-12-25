using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class PenSizeConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is PenSize)
		{
			return (uint)(int)value;
		}
		if (value is uint)
		{
			return (uint)value;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is PenSize)
		{
			return value;
		}
		if (value is uint num)
		{
			return num switch
			{
				1u => (object)PenSize.Small, 
				5u => PenSize.Medium, 
				11u => PenSize.Large, 
				_ => PenSize.Small, 
			};
		}
		return null;
	}
}

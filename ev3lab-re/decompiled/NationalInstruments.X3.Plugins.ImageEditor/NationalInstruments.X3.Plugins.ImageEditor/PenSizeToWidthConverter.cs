using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class PenSizeToWidthConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return ((PenSize)value) switch
		{
			PenSize.Small => (object)3.0, 
			PenSize.Medium => 5.0, 
			PenSize.Large => 9.0, 
			_ => 3.0, 
		};
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

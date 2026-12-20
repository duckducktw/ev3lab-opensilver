using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;

namespace NationalInstruments.X3.Base.View;

public class RemoveExtensionConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = value as string;
		if (!string.IsNullOrEmpty((string)value) && Path.HasExtension(text))
		{
			return Path.GetFileNameWithoutExtension(text);
		}
		return text;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

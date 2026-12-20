using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public class IfFileGUIDRemoveConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is string text && text.StartsWith("{B3080DD5-0047-4879-B185-F1131D09BDBE}"))
		{
			string path = text.Substring("{B3080DD5-0047-4879-B185-F1131D09BDBE}".Length);
			return Path.GetFileNameWithoutExtension(path);
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

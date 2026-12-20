using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class FirstLineConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			string text = value.ToString();
			return text.Split(new char[1] { '\r' }).FirstOrDefault();
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

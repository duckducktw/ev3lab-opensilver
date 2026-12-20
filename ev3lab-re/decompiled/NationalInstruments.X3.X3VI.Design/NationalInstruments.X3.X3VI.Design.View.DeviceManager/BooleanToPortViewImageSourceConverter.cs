using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View.DeviceManager;

public class BooleanToPortViewImageSourceConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = (bool)value;
		string text = parameter as string;
		string text2 = (flag ? "_Connected" : "_Disconnected");
		return "/NationalInstruments.X3.X3VI.Design;component/View/DeviceManager/Resources/HWPage_" + text + text2 + ".png";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

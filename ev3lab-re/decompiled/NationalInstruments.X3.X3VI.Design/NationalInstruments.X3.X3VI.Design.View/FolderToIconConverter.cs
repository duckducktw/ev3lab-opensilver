using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.X3VI.Design.View;

public class FolderToIconConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is bool)
		{
			if ((bool)value)
			{
				return "/NationalInstruments.X3.X3VI.Design;component/View/DeviceManager/Resources/folder-icon-closed.png";
			}
			return "/NationalInstruments.X3.X3VI.Design;component/View/DeviceManager/Resources/folder-icon-open.png";
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

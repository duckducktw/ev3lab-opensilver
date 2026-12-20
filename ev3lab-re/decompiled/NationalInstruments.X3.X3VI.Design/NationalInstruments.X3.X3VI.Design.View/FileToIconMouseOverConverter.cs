using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.View;

public class FileToIconMouseOverConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is FileFolderLinearViewModel fileFolderLinearViewModel)
		{
			if (fileFolderLinearViewModel.Name.EndsWith(".rgf"))
			{
				return "/NationalInstruments.X3.X3VI.Design;component/View/DeviceManager/Resources/file-icon-image-mouseover.png";
			}
			if (fileFolderLinearViewModel.Name.EndsWith(".rsf"))
			{
				return "/NationalInstruments.X3.X3VI.Design;component/View/DeviceManager/Resources/file-icon-sound-mouseover.png";
			}
			return "/NationalInstruments.X3.X3VI.Design;component/View/DeviceManager/Resources/file-icon-mouseover.png";
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.View.ProjectProperties;

public class FileTypeToImagePathMouseOverConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && value is FileType)
		{
			if ((FileType)value == FileType.Program)
			{
				return "/NationalInstruments.X3.X3VI.Design;component/Resources/program-icon-white.png";
			}
			if ((FileType)value == FileType.DataLogger)
			{
				return "/NationalInstruments.X3.X3VI.Design;component/Resources/experiment-icon-white.png";
			}
		}
		return "/NationalInstruments.X3.X3VI.Design;component/Resources/empty-icon.png";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

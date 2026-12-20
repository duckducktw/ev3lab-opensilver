using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.View.ProjectProperties;

public class FileTypeToShowHideVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		FileType? fileType = value as FileType?;
		if (fileType.HasValue)
		{
			return (object)((fileType != FileType.Program && fileType != FileType.DataLogger) ? Visibility.Collapsed : Visibility.Visible);
		}
		return (object)(Visibility)1;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

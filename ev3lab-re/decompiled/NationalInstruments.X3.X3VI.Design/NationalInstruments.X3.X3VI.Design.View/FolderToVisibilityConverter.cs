using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.X3.X3VI.Design.ViewModel;

namespace NationalInstruments.X3.X3VI.Design.View;

public class FolderToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (object)(!(value is FolderLinearViewModel) ? Visibility.Collapsed : Visibility.Visible);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

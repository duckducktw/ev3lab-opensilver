using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.Shell;

namespace NationalInstruments.X3.X3VI.Design.View.Themes;

public class WindowToRegularDocumentWindowVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is WelcomeRootWindow)
		{
			return (object)(Visibility)1;
		}
		return (object)(Visibility)0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

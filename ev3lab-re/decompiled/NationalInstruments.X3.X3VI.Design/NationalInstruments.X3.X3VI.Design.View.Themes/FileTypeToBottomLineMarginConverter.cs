using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.Shell;

namespace NationalInstruments.X3.X3VI.Design.View.Themes;

public class FileTypeToBottomLineMarginConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (value is WelcomeRootWindow)
		{
			return (object)new Thickness(2.0, 0.0, 2.0, 0.0);
		}
		return (object)new Thickness(1.0, 0.0, 1.0, 0.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.Shell;

namespace NationalInstruments.X3.X3VI.Design.View.Themes;

public class FileTypeToTabCenterSelectedConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is WelcomeRootWindow)
		{
			return "/NationalInstruments.X3.X3VI.Design;component/View/Themes/Resources/pp-tab-center-selected.png";
		}
		return "/NationalInstruments.X3.X3VI.Design;component/View/Themes/Resources/canvas-tab-center-selected.png";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.Shell;

namespace NationalInstruments.X3.X3VI.Design.View.Themes;

public class FileTypeToContextHelpConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is WelcomeRootWindow)
		{
			return "ProjectPropertiesProjectPropertiesPage";
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

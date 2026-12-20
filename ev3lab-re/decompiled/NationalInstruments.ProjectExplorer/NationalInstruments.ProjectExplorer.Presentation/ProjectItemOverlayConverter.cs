using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.ProjectExplorer.Presentation;

public class ProjectItemOverlayConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		ImageSource val = (ImageSource)((value is ImageSource) ? value : null);
		int num = 0;
		if (val != null)
		{
			num = 1;
		}
		return num;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

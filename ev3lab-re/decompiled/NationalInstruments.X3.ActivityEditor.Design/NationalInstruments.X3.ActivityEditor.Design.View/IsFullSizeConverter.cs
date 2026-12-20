using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.GuidedHelpFramework.Model;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public class IsFullSizeConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is GuidedHelpSize)
		{
			return (GuidedHelpSize)value == GuidedHelpSize.Full;
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

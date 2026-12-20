using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.LabVIEW.VI.Design;

public class BooleanToImageConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null && (bool)value)
		{
			return ResourceHelpers.LoadBitmapImage(this, "/Designer/Resources/BlockDiagram/TrueConstant_16x16.png");
		}
		return ResourceHelpers.LoadBitmapImage(this, "/Designer/Resources/BlockDiagram/FalseConstant_16x16.png");
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

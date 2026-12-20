using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ConcatenateToImageSrcConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string imageName = "Designer/Resources/BlockDiagram/BuildArray_16x16.png";
		if ((bool)value)
		{
			imageName = "Designer/Resources/BlockDiagram/ConcatenateInputs_16x16.png";
		}
		return ResourceHelpers.LoadBitmapImage(this, imageName);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

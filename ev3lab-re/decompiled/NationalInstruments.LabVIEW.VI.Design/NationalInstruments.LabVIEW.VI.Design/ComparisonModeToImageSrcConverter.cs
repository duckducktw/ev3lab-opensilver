using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ComparisonModeToImageSrcConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string imageName = "Designer/Resources/BlockDiagram/CompareElements_16x16.png";
		if ((ComparisonMode)value == ComparisonMode.CompareAggregates)
		{
			imageName = "Designer/Resources/BlockDiagram/CompareAggregates_16x16.png";
		}
		return ResourceHelpers.LoadBitmapImage(this, imageName);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ComparisonModeToTextConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((ComparisonMode)value == ComparisonMode.CompareAggregates)
		{
			return "Set Compare Elements";
		}
		return "Set Compare Aggregates";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

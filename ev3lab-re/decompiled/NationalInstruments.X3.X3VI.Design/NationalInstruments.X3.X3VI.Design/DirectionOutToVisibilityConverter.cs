using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.X3VI.Design;

public class DirectionOutToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Direction && (Direction)value == Direction.Output)
		{
			return (object)(Visibility)0;
		}
		return (object)(Visibility)1;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

[ValueConversion(typeof(Direction), typeof(HorizontalAlignment))]
public class TerminalDirectionToAlignmentConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		Direction direction = (Direction)value;
		if (direction == Direction.Output)
		{
			return (object)(HorizontalAlignment)2;
		}
		return (object)(HorizontalAlignment)0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

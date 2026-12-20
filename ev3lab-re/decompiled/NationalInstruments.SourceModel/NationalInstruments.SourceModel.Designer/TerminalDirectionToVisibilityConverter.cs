using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

[ValueConversion(typeof(Direction), typeof(Visibility))]
public class TerminalDirectionToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		Direction direction = (Direction)value;
		Direction direction2 = Direction.None;
		if (parameter != null)
		{
			direction2 = (Direction)Enum.Parse(typeof(Direction), (string)parameter, ignoreCase: true);
		}
		if (direction == direction2)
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

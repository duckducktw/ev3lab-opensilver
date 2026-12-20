using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.View.ProjectProperties;

public class VariableTypeToTextConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			switch ((X3Type)value)
			{
			case X3Type.X3Numeric:
				return "Numeric";
			case X3Type.X3String:
				return "Text";
			case X3Type.X3Boolean:
				return "Boolean";
			case X3Type.X3NumericArray:
				return "Numeric Array";
			case X3Type.X3BooleanArray:
				return "Boolean Array";
			}
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

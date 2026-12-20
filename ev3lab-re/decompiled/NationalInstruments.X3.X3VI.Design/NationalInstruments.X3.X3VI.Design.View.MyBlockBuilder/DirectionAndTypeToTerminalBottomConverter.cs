using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.View.MyBlockBuilder;

public class DirectionAndTypeToTerminalBottomConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Tuple<bool, X3Type>)
		{
			bool item = ((Tuple<bool, X3Type>)value).Item1;
			X3Type item2 = ((Tuple<bool, X3Type>)value).Item2;
			if (item)
			{
				switch (item2)
				{
				case X3Type.X3Numeric:
					return "/NationalInstruments.X3.X3VI.Design;component/View/MyBlockBuilder/Resources/terminal-input-numeric.png";
				case X3Type.X3String:
					return "/NationalInstruments.X3.X3VI.Design;component/View/MyBlockBuilder/Resources/terminal-input-text.png";
				case X3Type.X3Boolean:
					return "/NationalInstruments.X3.X3VI.Design;component/View/MyBlockBuilder/Resources/terminal-input-boolean.png";
				case X3Type.X3NumericArray:
					return "/NationalInstruments.X3.X3VI.Design;component/View/MyBlockBuilder/Resources/terminal-input-numeric-array.png";
				case X3Type.X3BooleanArray:
					return "/NationalInstruments.X3.X3VI.Design;component/View/MyBlockBuilder/Resources/terminal-input-boolean-array.png";
				}
			}
			else
			{
				switch (item2)
				{
				case X3Type.X3Numeric:
					return "/NationalInstruments.X3.X3VI.Design;component/View/MyBlockBuilder/Resources/terminal-output-numeric.png";
				case X3Type.X3String:
					return "/NationalInstruments.X3.X3VI.Design;component/View/MyBlockBuilder/Resources/terminal-output-text.png";
				case X3Type.X3Boolean:
					return "/NationalInstruments.X3.X3VI.Design;component/View/MyBlockBuilder/Resources/terminal-output-boolean.png";
				case X3Type.X3NumericArray:
					return "/NationalInstruments.X3.X3VI.Design;component/View/MyBlockBuilder/Resources/terminal-output-numeric-array.png";
				case X3Type.X3BooleanArray:
					return "/NationalInstruments.X3.X3VI.Design;component/View/MyBlockBuilder/Resources/terminal-output-boolean-array.png";
				}
			}
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

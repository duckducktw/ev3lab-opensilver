using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.View.MyBlockBuilder;

public class DirectionAndTypeToTooltipConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Tuple<bool, X3Type>)
		{
			string text = (((Tuple<bool, X3Type>)value).Item1 ? NationalInstruments.X3.Localization.MyBlockBuilder.InputRadioButtonLabel : NationalInstruments.X3.Localization.MyBlockBuilder.OutputRadioButtonLabel);
			X3Type item = ((Tuple<bool, X3Type>)value).Item2;
			string empty = string.Empty;
			switch (item)
			{
			case X3Type.X3Numeric:
				empty = NationalInstruments.X3.Localization.MyBlockBuilder.DataTypeNumber;
				break;
			case X3Type.X3String:
				empty = NationalInstruments.X3.Localization.MyBlockBuilder.DataTypeText;
				break;
			case X3Type.X3Boolean:
				empty = NationalInstruments.X3.Localization.MyBlockBuilder.DataTypeBoolean;
				break;
			case X3Type.X3NumericArray:
				empty = NationalInstruments.X3.Localization.MyBlockBuilder.DataTypeNumericArray;
				break;
			case X3Type.X3BooleanArray:
				empty = NationalInstruments.X3.Localization.MyBlockBuilder.DataTypeBooleanArray;
				break;
			default:
				return null;
			}
			return empty + " " + text;
		}
		return null;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

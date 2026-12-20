using System;
using System.Globalization;
using System.Windows.Data;
using NationalInstruments.LabVIEW.VI.ViewModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public class SelectedItemConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = parameter as string;
		if (value is DataItemEditor dataItemEditor)
		{
			if (text == "MoveUp")
			{
				return dataItemEditor.CanMoveUp;
			}
			if (text == "MoveDown")
			{
				return dataItemEditor.CanMoveDown;
			}
			return true;
		}
		return false;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

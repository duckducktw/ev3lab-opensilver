using System;
using System.Globalization;
using System.Windows.Data;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public class AddParameterToFileName : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = value as string;
		string text2 = parameter as string;
		if (text != null && text2 != null)
		{
			string[] array = text.Split(new char[1] { '.' });
			if (array.Length > 1)
			{
				string[] array3;
				string[] array2 = (array3 = array);
				int num = array.Length - 2;
				nint num2 = num;
				array2[num] = array3[num2] + text2;
				return string.Join(".", array);
			}
		}
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class NotLastItemToVisibilityConverter : IValueConverter
{
	public ModeSelectorCategory Category { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		IEnumerable<object> enumerable = new List<object>();
		if (Category != null)
		{
			if (Category.Categories != null)
			{
				enumerable = enumerable.Concat(Category.Categories);
			}
			if (Category.Blocks != null)
			{
				enumerable = enumerable.Concat(Category.Blocks);
			}
		}
		if (enumerable.Count() == 0 || value == enumerable.Last())
		{
			return (object)(Visibility)1;
		}
		return (object)(Visibility)0;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

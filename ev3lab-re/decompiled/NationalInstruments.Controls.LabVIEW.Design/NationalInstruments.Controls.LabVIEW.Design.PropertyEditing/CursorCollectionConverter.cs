using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public class CursorCollectionConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		IEnumerable<Cursor> source = (value as IEnumerable<Cursor>) ?? Enumerable.Empty<Cursor>();
		return source.Select((Cursor c) => new CursorWrapper(c));
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

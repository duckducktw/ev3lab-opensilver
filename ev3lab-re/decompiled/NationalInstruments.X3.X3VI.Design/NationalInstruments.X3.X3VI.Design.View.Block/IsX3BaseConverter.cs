using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public abstract class IsX3BaseConverter : IValueConverter
{
	private X3Type _x3Type;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	protected IsX3BaseConverter(X3Type x3Type)
	{
		_x3Type = x3Type;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (object)(((X3Type)value != _x3Type) ? Visibility.Collapsed : Visibility.Visible);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

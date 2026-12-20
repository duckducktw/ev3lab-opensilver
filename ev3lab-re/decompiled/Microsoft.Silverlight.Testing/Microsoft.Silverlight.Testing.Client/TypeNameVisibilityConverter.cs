using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Microsoft.Silverlight.Testing.Client;

public class TypeNameVisibilityConverter : IValueConverter
{
	protected virtual bool IsInverted => false;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		bool flag = false;
		if (parameter != null && value != null)
		{
			if (!(parameter is string text))
			{
				throw new InvalidOperationException("The parameter must be of type System.String.");
			}
			Type type = value.GetType();
			flag = type.Name == text || type.FullName == text;
		}
		if (IsInverted)
		{
			flag = !flag;
		}
		return (object)(!flag ? Visibility.Collapsed : Visibility.Visible);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}

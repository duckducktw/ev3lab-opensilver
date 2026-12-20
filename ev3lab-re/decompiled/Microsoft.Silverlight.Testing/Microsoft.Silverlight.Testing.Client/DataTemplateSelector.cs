using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Microsoft.Silverlight.Testing.Client;

public sealed class DataTemplateSelector : IValueConverter
{
	public DataTemplate DefaultDataTemplate { get; set; }

	public DataTemplate TestMethodTemplate { get; set; }

	public DataTemplate TestClassTemplate { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value != null)
		{
			Type type = value.GetType();
			if (typeof(TestMethodData).TypeHandle == (object?)type.TypeHandle)
			{
				return TestMethodTemplate;
			}
			if (typeof(TestClassData).TypeHandle == (object?)type.TypeHandle)
			{
				return TestClassTemplate;
			}
		}
		return DefaultDataTemplate;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}

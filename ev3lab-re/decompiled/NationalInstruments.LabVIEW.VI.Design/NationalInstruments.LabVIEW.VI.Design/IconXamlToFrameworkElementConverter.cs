using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using NationalInstruments.Core;

namespace NationalInstruments.LabVIEW.VI.Design;

public class IconXamlToFrameworkElementConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		string text = value as string;
		if (!string.IsNullOrEmpty(text))
		{
			Panel val = (Panel)XamlReader.Load(text);
			if (val != null)
			{
				UIHelpers.SetClipToBounds((DependencyObject)(object)val, clipToBounds: true);
				((UIElement)val).UseLayoutRounding = true;
				return val;
			}
		}
		object obj = ApplicationSeam.Current.Resources[(object)"DefaultIcon"];
		DataTemplate val2 = (DataTemplate)((obj is DataTemplate) ? obj : null);
		if (val2 != null)
		{
			DependencyObject val3 = val2.LoadContent();
			FrameworkElement val4 = (FrameworkElement)(object)((val3 is FrameworkElement) ? val3 : null);
			((UIElement)val4).UseLayoutRounding = true;
			return val4;
		}
		return (object)new Canvas();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}

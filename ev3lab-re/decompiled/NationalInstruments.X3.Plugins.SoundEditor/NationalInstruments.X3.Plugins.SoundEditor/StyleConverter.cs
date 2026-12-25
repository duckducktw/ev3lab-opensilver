using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class StyleConverter : DependencyObject, IValueConverter
{
	public static readonly DependencyProperty Style1Property = DependencyProperty.Register("Style1", typeof(Style), typeof(StyleConverter), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty Style2Property = DependencyProperty.Register("Style2", typeof(Style), typeof(StyleConverter), new PropertyMetadata((PropertyChangedCallback)null));

	public Style Style1
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Style)((DependencyObject)this).GetValue(Style1Property);
		}
		set
		{
			((DependencyObject)this).SetValue(Style1Property, (object)value);
		}
	}

	public Style Style2
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Style)((DependencyObject)this).GetValue(Style2Property);
		}
		set
		{
			((DependencyObject)this).SetValue(Style2Property, (object)value);
		}
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if ((bool)value)
		{
			return Style1;
		}
		return Style2;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	static StyleConverter()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
	}
}

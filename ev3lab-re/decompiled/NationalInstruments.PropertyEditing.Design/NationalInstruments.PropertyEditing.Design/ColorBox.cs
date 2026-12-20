using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.ShellControls;

namespace NationalInstruments.PropertyEditing.Design;

public partial class ColorBox : UserControl
{
	private static bool _colorPickerOpen = false;

	private Popup _popup;

	public static readonly DependencyProperty ColorProperty = DependencyProperty.Register("Color", typeof(Color), typeof(ColorBox), new PropertyMetadata((PropertyChangedCallback)OnColorChanged));




	public Color Color
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(ColorProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ColorProperty, (object)value);
		}
	}

	public ColorBox()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)_colorBox).MouseLeftButtonUp += ColorBox_MouseLeftButtonUp;
	}

	private void ColorBox_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		Point position = ((MouseEventArgs)e).GetPosition((UIElement)null);
		Rectangle val = (Rectangle)sender;
		DataTemplate val2 = (DataTemplate)((FrameworkElement)this).Resources[(object)"ColorPicker"];
		FrameworkElement val3 = (FrameworkElement)val2.LoadContent();
		if (val3 != null && !_colorPickerOpen)
		{
			_popup = (Popup)val3.FindName("ColorPickerPopup");
			((FrameworkElement)_popup).DataContext = val;
			ColorPicker colorPicker = (ColorPicker)val3.FindName("ColorPicker");
			colorPicker.Color = Color;
			TextBlock val4 = (TextBlock)val3.FindName("Title");
			val4.Text = ((((FrameworkElement)val).Name == "StartValue") ? "Start Color" : "End Color");
			_popup.HorizontalOffset = position.X - 400.0;
			_popup.VerticalOffset = position.Y;
			_popup.IsOpen = true;
			_colorPickerOpen = true;
		}
	}

	private void ColorPickerMouseLeave(object sender, MouseEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		_popup.IsOpen = false;
		Border val = (Border)_popup.Child;
		Grid val2 = (Grid)val.Child;
		ColorPicker colorPicker = (ColorPicker)((FrameworkElement)val2).FindName("ColorPicker");
		Color = colorPicker.Color;
		_colorPickerOpen = false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	internal static Color GetColorFromBrush(object value)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (value is SolidColorBrush)
		{
			return ((SolidColorBrush)value).Color;
		}
		if (value is LinearGradientBrush)
		{
			return ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)(LinearGradientBrush)value).GradientStops)[0].Color;
		}
		if (value is RadialGradientBrush)
		{
			return ((PresentationFrameworkCollection<GradientStop>)(object)((GradientBrush)(RadialGradientBrush)value).GradientStops)[0].Color;
		}
		return Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
	}

	private static void OnColorChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		if (sender is ColorBox colorBox)
		{
			((Shape)colorBox._colorBox).Fill = (Brush)new SolidColorBrush(colorBox.Color);
		}
	}

	[DebuggerNonUserCode]
	static ColorBox()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
	}
}

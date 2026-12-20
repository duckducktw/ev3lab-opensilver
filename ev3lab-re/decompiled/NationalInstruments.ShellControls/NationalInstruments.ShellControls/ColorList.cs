using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.ShellControls;

public class ColorList : ItemsControl
{
	private const int MaxColors = 5;

	private EventHandler<ColorListEventArgs> _privateBackingFieldForEvent_ColorPickedEvent;

	public static readonly DependencyProperty ShowGraduationsProperty = DependencyProperty.Register("ShowGraduations", typeof(bool), typeof(ColorList), new PropertyMetadata((object)false));

	public static readonly DependencyProperty NoGraduationsTemplateProperty = DependencyProperty.Register("NoGraduationsTemplate", typeof(DataTemplate), typeof(ColorList), (PropertyMetadata)null);

	public static readonly DependencyProperty GraduationsTemplateProperty = DependencyProperty.Register("GraduationsTemplate", typeof(DataTemplate), typeof(ColorList), (PropertyMetadata)null);

	private double[] _lighterFactors = new double[5] { 0.95, 0.85, 0.75, 0.65, 0.5 };

	private double[] _darkerFactors = new double[5] { 1.5, 1.35, 1.25, 1.15, 1.05 };

	private double[] _midRangeFactors = new double[5] { 1.8, 1.6, 1.4, 0.75, 0.5 };

	public bool ShowGraduations
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowGraduationsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShowGraduationsProperty, (object)value);
		}
	}

	public DataTemplate NoGraduationsTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(NoGraduationsTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(NoGraduationsTemplateProperty, (object)value);
		}
	}

	public DataTemplate GraduationsTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(GraduationsTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GraduationsTemplateProperty, (object)value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<ColorListEventArgs> ColorPickedEvent
	{
		add
		{
			_privateBackingFieldForEvent_ColorPickedEvent = (EventHandler<ColorListEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_ColorPickedEvent, value);
		}
		remove
		{
			_privateBackingFieldForEvent_ColorPickedEvent = (EventHandler<ColorListEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_ColorPickedEvent, value);
		}
	}

	protected virtual void OnColorPicked(ColorListEventArgs e)
	{
		EventHandler<ColorListEventArgs> privateBackingFieldForEvent_ColorPickedEvent = _privateBackingFieldForEvent_ColorPickedEvent;
		if (!object.ReferenceEquals(privateBackingFieldForEvent_ColorPickedEvent, null))
		{
			privateBackingFieldForEvent_ColorPickedEvent(this, e);
		}
	}

	public ColorList()
	{
		base.DefaultStyleKey = typeof(ColorList);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void AddEventHandlers(DependencyObject obj)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		if (obj is Panel)
		{
			foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)obj).Children)
			{
				AddEventHandlers((DependencyObject)(object)item);
			}
			return;
		}
		if (obj is Border)
		{
			AddEventHandlers((DependencyObject)(object)((Border)obj).Child);
			return;
		}
		if (obj is Shape)
		{
			((UIElement)(Shape)obj).MouseLeftButtonDown += ColorMouseLeftButtonDown;
			((UIElement)(Shape)obj).MouseEnter += ColorMouseEnter;
			((UIElement)(Shape)obj).MouseLeave += ColorMouseLeave;
			return;
		}
		throw new NotSupportedException("Can only support panels, shapes or borders as children");
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		DependencyObject val = null;
		if (!ShowGraduations)
		{
			val = NoGraduationsTemplate.LoadContent();
			AddEventHandlers(val);
		}
		else
		{
			val = GraduationsTemplate.LoadContent();
			AddEventHandlers(val);
		}
		return val;
	}

	private void ColorMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Shape val = (Shape)sender;
		Brush fill = val.Fill;
		OnColorPicked(new ColorListEventArgs(fill));
	}

	private void ColorMouseEnter(object sender, MouseEventArgs args)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		Shape val = (Shape)sender;
		val.StrokeThickness = 1.0;
		val.Stroke = (Brush)new SolidColorBrush(Colors.White);
	}

	private void ColorMouseLeave(object sender, MouseEventArgs args)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		Shape val = (Shape)sender;
		if (((FrameworkElement)val).Name == "_themeRow" || ((FrameworkElement)val).Name == "_standardRow")
		{
			val.Stroke = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)204, (byte)204, (byte)204));
			return;
		}
		val.Stroke = (Brush)new SolidColorBrush(Colors.Transparent);
		val.StrokeThickness = 0.0;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ColorList", Justification = "TODO")]
	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected Obj, but got Unknown
		base.PrepareContainerForItemOverride(element, item);
		if (!ShowGraduations)
		{
			object obj = ((FrameworkElement)element).FindName("_standardRow");
			Shape val = (Shape)((obj is Shape) ? obj : null);
			if (val == null)
			{
				return;
			}
			if (item is Color)
			{
				val.Fill = (Brush)new SolidColorBrush((Color)item);
				return;
			}
			if (item is Brush)
			{
				val.Fill = (Brush)item;
				return;
			}
			throw new NotSupportedException("Can only support colors and brushes in ColorList");
		}
		GetBrushAndColor(item, out var brush, out var color);
		object obj2 = ((FrameworkElement)element).FindName("_themeRow");
		Shape val2 = (Shape)((obj2 is Shape) ? obj2 : null);
		if (val2 != null)
		{
			val2.Fill = brush;
		}
		double[] multipliers = GetMultipliers(Brightness(color));
		object obj3 = ((FrameworkElement)element).FindName("_themeColumn");
		Panel val3 = (Panel)((obj3 is Panel) ? obj3 : null);
		for (int i = 0; i < 5; i++)
		{
			if (i <= ((PresentationFrameworkCollection<UIElement>)(object)val3.Children).Count)
			{
				Shape val4 = (Shape)((PresentationFrameworkCollection<UIElement>)(object)val3.Children)[i];
				Color val5 = default;
				val5.R = (byte)Limit(AdjustColor((int)color.R, multipliers[i]));
				val5.G = (byte)Limit(AdjustColor((int)color.G, multipliers[i]));
				val5.B = (byte)Limit(AdjustColor((int)color.B, multipliers[i]));
				val5.A = color.A;
				val4.Fill = (Brush)new SolidColorBrush(val5);
			}
		}
	}

	private double[] GetMultipliers(double brightness)
	{
		if (brightness < 0.25)
		{
			return _darkerFactors;
		}
		if (brightness > 0.75)
		{
			return _lighterFactors;
		}
		return _midRangeFactors;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ColorList", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ShowGraduations", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void GetBrushAndColor(object item, out Brush brush, out Color color)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (item is Color)
		{
			brush = (Brush)new SolidColorBrush((Color)item);
			color = (Color)item;
			return;
		}
		if (item is Brush)
		{
			brush = (Brush)item;
			if ((object)((object)brush).GetType() == typeof(SolidColorBrush))
			{
				color = ((SolidColorBrush)brush).Color;
				return;
			}
			throw new NotSupportedException("Can only support colors and solid color brushes in ColorList when ShowGraduations is true");
		}
		throw new NotSupportedException("Can only support colors and brushes in ColorList");
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private double AdjustColor(double color, double factor)
	{
		double num = color;
		if (factor > 1.0)
		{
			color = 255.0 - color;
			color *= factor - 1.0;
			return color + num;
		}
		color *= 1.0 - factor;
		return num - color;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private double Limit(double value)
	{
		if (value < 0.0)
		{
			return 0.0;
		}
		if (value > 255.0)
		{
			return 255.0;
		}
		return value;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private double Brightness(Color color)
	{
		return Math.Sqrt((double)(int)color.R * (double)(int)color.R + (double)(int)color.G * (double)(int)color.G + (double)(int)color.B * (double)(int)color.B) / 441.0;
	}

	static ColorList()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
	}
}

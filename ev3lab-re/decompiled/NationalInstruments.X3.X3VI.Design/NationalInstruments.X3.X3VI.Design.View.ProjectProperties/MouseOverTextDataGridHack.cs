using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.X3.X3VI.Design.View.ProjectProperties;

public partial class MouseOverTextDataGridHack : UserControl
{
	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(MouseOverTextDataGridHack), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		((MouseOverTextDataGridHack)(object)d).UpdateText((string)e.NewValue);
	})));

	public static readonly DependencyProperty OverrideForegroundColorProperty = DependencyProperty.Register("OverrideForegroundColor", typeof(Brush), typeof(MouseOverTextDataGridHack), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		((MouseOverTextDataGridHack)(object)d).UpdateForegroundColor((Brush)e.NewValue);
	})));

	public static readonly DependencyProperty ListenAttachedForegroundProperty = DependencyProperty.RegisterAttached("ListenAttachedForeground", typeof(object), typeof(MouseOverDataGridHack), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		((MouseOverTextDataGridHack)(object)d).UpdateVisibility();
	})));




	public string Text
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TextProperty, (object)value);
		}
	}

	public Brush OverrideForegroundColor
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(OverrideForegroundColorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(OverrideForegroundColorProperty, (object)value);
		}
	}

	public Brush OverrideForegroundMouseOverColor { get; set; }

	private void UpdateText(string text)
	{
		_textBlock.Text = text;
	}

	private void UpdateForegroundColor(Brush brush)
	{
		if (brush != null)
		{
			_textBlock.Foreground = OverrideForegroundColor;
		}
	}

	public MouseOverTextDataGridHack()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		InitializeComponent();
		Binding val = new Binding("Foreground");
		val.Source = this;
		Binding val2 = val;
		((FrameworkElement)this).SetBinding(ListenAttachedForegroundProperty, val2);
	}

	private void UpdateVisibility()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Brush foreground = ((Control)this).Foreground;
		SolidColorBrush val = (SolidColorBrush)(object)((foreground is SolidColorBrush) ? foreground : null);
		if (val == null)
		{
			return;
		}
		Color color = val.Color;
		if (color.R == byte.MaxValue)
		{
			Color color2 = val.Color;
			if (color2.G == byte.MaxValue)
			{
				Color color3 = val.Color;
				if (color3.B == byte.MaxValue)
				{
					Color color4 = val.Color;
					if (color4.A == byte.MaxValue)
					{
						_textBlock.Foreground = OverrideForegroundMouseOverColor;
						return;
					}
				}
			}
		}
		_textBlock.Foreground = OverrideForegroundColor;
	}

	[DebuggerNonUserCode]
	static MouseOverTextDataGridHack()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
	}
}

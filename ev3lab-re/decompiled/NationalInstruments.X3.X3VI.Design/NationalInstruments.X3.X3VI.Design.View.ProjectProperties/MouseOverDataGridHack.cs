using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.X3VI.Design.View.ProjectProperties;

public partial class MouseOverDataGridHack : UserControl
{
	public static readonly DependencyProperty IconSourceProperty = DependencyProperty.Register("IconSource", typeof(string), typeof(MouseOverDataGridHack), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		((MouseOverDataGridHack)(object)d).UpdateIcon((string)e.NewValue);
	})));

	public static readonly DependencyProperty IconMouseOverSourceProperty = DependencyProperty.Register("IconMouseOverSource", typeof(string), typeof(MouseOverDataGridHack), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		((MouseOverDataGridHack)(object)d).UpdateIconMouseOver((string)e.NewValue);
	})));

	public static readonly DependencyProperty ListenAttachedForegroundProperty = DependencyProperty.RegisterAttached("ListenAttachedForeground", typeof(object), typeof(MouseOverDataGridHack), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		((MouseOverDataGridHack)(object)d).UpdateVisibility();
	})));





	public string IconSource
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(IconSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IconSourceProperty, (object)value);
		}
	}

	public string IconMouseOverSource
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(IconMouseOverSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IconMouseOverSourceProperty, (object)value);
		}
	}

	private void UpdateIcon(string source)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		if (!string.IsNullOrEmpty(source))
		{
			_icon.Source = (ImageSource)new BitmapImage(new Uri(source, UriKind.Relative));
		}
	}

	private void UpdateIconMouseOver(string source)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		if (!string.IsNullOrEmpty(source))
		{
			_iconMouseOver.Source = (ImageSource)new BitmapImage(new Uri(source, UriKind.Relative));
		}
	}

	public MouseOverDataGridHack()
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
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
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
						((UIElement)_icon).Visibility = (Visibility)1;
						((UIElement)_iconMouseOver).Visibility = (Visibility)0;
						return;
					}
				}
			}
		}
		((UIElement)_icon).Visibility = (Visibility)0;
		((UIElement)_iconMouseOver).Visibility = (Visibility)1;
	}

	[DebuggerNonUserCode]
	static MouseOverDataGridHack()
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

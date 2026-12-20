using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace NationalInstruments.X3.X3VI.Design.View.ProjectProperties;

public partial class MouseOverCheckBoxDataGridHack : UserControl
{
	public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.Register("IsChecked", typeof(bool?), typeof(MouseOverCheckBoxDataGridHack), (PropertyMetadata)null);

	public static readonly DependencyProperty ListenAttachedForegroundProperty = DependencyProperty.RegisterAttached("ListenAttachedForeground", typeof(object), typeof(MouseOverCheckBoxDataGridHack), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		((MouseOverCheckBoxDataGridHack)(object)d).UpdateVisibility();
	})));





	public bool? IsChecked
	{
		get
		{
			return (bool?)((DependencyObject)this).GetValue(IsCheckedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsCheckedProperty, (object)value);
		}
	}

	public MouseOverCheckBoxDataGridHack()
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
						((UIElement)White).Visibility = (Visibility)0;
						((UIElement)Normal).Visibility = (Visibility)1;
						return;
					}
				}
			}
		}
		((UIElement)Normal).Visibility = (Visibility)0;
		((UIElement)White).Visibility = (Visibility)1;
	}

	[DebuggerNonUserCode]
	static MouseOverCheckBoxDataGridHack()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
	}
}

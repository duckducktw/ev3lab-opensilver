using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class AdornerBackground : UserControl
{
	public static readonly DependencyProperty HideHeaderProperty = DependencyProperty.Register("HideHeader", typeof(bool), typeof(AdornerBackground), new PropertyMetadata((object)false, (PropertyChangedCallback)HideHeaderUpdate));

	public static readonly DependencyProperty BodyContentProperty = DependencyProperty.Register("BodyContent", typeof(FrameworkElement), typeof(AdornerBackground), new PropertyMetadata((PropertyChangedCallback)UpdateBodyContent));

	public static readonly DependencyProperty HeaderContentProperty = DependencyProperty.Register("HeaderContent", typeof(FrameworkElement), typeof(AdornerBackground), new PropertyMetadata((PropertyChangedCallback)UpdateHeaderContent));






	public bool HideHeader
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(HideHeaderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HideHeaderProperty, (object)value);
		}
	}

	public FrameworkElement BodyContent
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (FrameworkElement)((DependencyObject)this).GetValue(BodyContentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BodyContentProperty, (object)value);
		}
	}

	public FrameworkElement HeaderContent
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (FrameworkElement)((DependencyObject)this).GetValue(HeaderContentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HeaderContentProperty, (object)value);
		}
	}

	private static void HideHeaderUpdate(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AdornerBackground adornerBackground = (AdornerBackground)(object)d;
		((UIElement)adornerBackground.HeaderGrid).Visibility = (((bool)e.NewValue) ? Visibility.Collapsed : Visibility.Visible);
	}

	private static void UpdateBodyContent(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AdornerBackground adornerBackground = (AdornerBackground)(object)d;
		adornerBackground.BodyContentControl.Content = e.NewValue;
	}

	private static void UpdateHeaderContent(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AdornerBackground adornerBackground = (AdornerBackground)(object)d;
		adornerBackground.HeaderContentControl.Content = e.NewValue;
	}

	public AdornerBackground()
	{
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	static AdornerBackground()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
	}
}

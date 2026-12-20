using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NationalInstruments.SourceModel.Shell;

public partial class HyperlinkButton : UserControl
{
	public static readonly DependencyProperty HyperlinkContentProperty;

	public static readonly RoutedEvent ClickEvent;

	private RoutedEventHandler m_Click;




	public string HyperlinkContent
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(HyperlinkContentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HyperlinkContentProperty, (object)value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event RoutedEventHandler Click
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_Click;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Click, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_Click;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Click, value2, val2);
			}
			while (val != val2);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static HyperlinkButton()
	{
		HyperlinkContentProperty = DependencyProperty.Register("HyperlinkContent", typeof(string), typeof(FrameworkElement), (PropertyMetadata)null);
	}

	public HyperlinkButton()
	{
		InitializeComponent();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnMouseEnter(object sender, MouseEventArgs e)
	{
		hyperlinkContentText.TextDecorations = null;
		((FrameworkElement)hyperlinkContentText).Cursor = Cursors.Hand;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnMouseLeave(object sender, MouseEventArgs e)
	{
		hyperlinkContentText.TextDecorations = null;
		((FrameworkElement)hyperlinkContentText).Cursor = Cursors.Arrow;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
		if (this.m_Click != null)
		{
			this.m_Click.Invoke((object)this, (RoutedEventArgs)(object)e);
		}
	}

}

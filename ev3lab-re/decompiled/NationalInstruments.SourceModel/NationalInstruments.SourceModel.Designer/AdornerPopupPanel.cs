using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.ShellControls;

namespace NationalInstruments.SourceModel.Designer;

[TemplatePart(Name = "PART_closeButton", Type = typeof(Button))]
public class AdornerPopupPanel : ContentControl
{
	private Button _closeButton;

	public static readonly DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(AdornerPopupPanel), new PropertyMetadata((object)string.Empty));

	private RoutedEventHandler m_CloseButtonClicked;

	public string Title
	{
		get
		{
			return ((DependencyObject)this).GetValue(TitleProperty) as string;
		}
		set
		{
			((DependencyObject)this).SetValue(TitleProperty, (object)value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event RoutedEventHandler CloseButtonClicked
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_CloseButtonClicked;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_CloseButtonClicked, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_CloseButtonClicked;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_CloseButtonClicked, value2, val2);
			}
			while (val != val2);
		}
	}

	public AdornerPopupPanel()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(AdornerPopupPanel);
		((FrameworkElement)this).Style = ThemeHelpers.GetThemeStyle(typeof(AdornerPopupPanel));
		((UIElement)this).MouseLeftButtonDown += HandleMouseLeftButtonDown;
	}

	private static void HandleMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		_closeButton = (Button)base.GetTemplateChild("PART_closeButton");
		if (_closeButton != null)
		{
			((ButtonBase)_closeButton).Click += HandleCloseButtonClick;
		}
	}

	private void HandleCloseButtonClick(object sender, RoutedEventArgs e)
	{
		if (this.m_CloseButtonClicked != null)
		{
			this.m_CloseButtonClicked.Invoke(sender, e);
		}
	}

	static AdornerPopupPanel()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
	}
}

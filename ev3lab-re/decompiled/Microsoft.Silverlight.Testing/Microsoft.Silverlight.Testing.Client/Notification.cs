using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Microsoft.Silverlight.Testing.Client;

[TemplatePart(Name = "CloseButton", Type = typeof(ButtonBase))]
public class Notification : ContentControl
{
	private const string CloseButtonName = "CloseButton";

	public static readonly DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(Notification), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty CloseButtonVisibilityProperty = DependencyProperty.Register("CloseButtonVisibility", typeof(Visibility), typeof(Notification), new PropertyMetadata((object)(Visibility)0));

	private ButtonBase _close;

	private RoutedEventHandler m_Closed;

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

	public Visibility CloseButtonVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(CloseButtonVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(CloseButtonVisibilityProperty, (object)value);
		}
	}

	public event RoutedEventHandler Closed
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_Closed;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Closed, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			RoutedEventHandler val = this.m_Closed;
			RoutedEventHandler val2;
			do
			{
				val2 = val;
				RoutedEventHandler value2 = (RoutedEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m_Closed, value2, val2);
			}
			while (val != val2);
		}
	}

	public Notification()
	{
		base.DefaultStyleKey = typeof(Notification);
	}

	protected virtual void OnClosed(RoutedEventArgs e)
	{
		RoutedEventHandler closed = this.m_Closed;
		if (closed != null)
		{
			closed.Invoke((object)this, e);
		}
	}

	public override void OnApplyTemplate()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		if (_close != null)
		{
			_close.Click -= OnCloseClick;
		}
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("CloseButton");
		_close = (ButtonBase)(object)((templateChild is ButtonBase) ? templateChild : null);
		if (_close != null)
		{
			_close.Click += OnCloseClick;
		}
	}

	private void OnCloseClick(object sender, RoutedEventArgs e)
	{
		OnClosed(e);
	}

	static Notification()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
	}
}

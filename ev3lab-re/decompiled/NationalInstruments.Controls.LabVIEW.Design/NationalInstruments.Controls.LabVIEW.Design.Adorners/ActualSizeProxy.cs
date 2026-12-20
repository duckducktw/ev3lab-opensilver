using System;
using System.Windows;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class ActualSizeProxy : DependencyObject, IWeakEventListener
{
	public static readonly DependencyProperty SizeSourceProperty = DependencyProperty.Register("SizeSource", typeof(FrameworkElement), typeof(ActualSizeProxy), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is ActualSizeProxy actualSizeProxy)
		{
			actualSizeProxy.OnSourceChanged(e);
		}
	})));

	private static readonly DependencyProperty _actualWidthValueProperty = DependencyProperty.Register("ActualWidthValue", typeof(double), typeof(ActualSizeProxy), (PropertyMetadata)null);

	private static readonly DependencyProperty _actualHeightValueProperty = DependencyProperty.Register("ActualHeightValue", typeof(double), typeof(ActualSizeProxy), (PropertyMetadata)null);

	public FrameworkElement SizeSource
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (FrameworkElement)((DependencyObject)this).GetValue(SizeSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SizeSourceProperty, (object)value);
		}
	}

	public double ActualWidthValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(_actualWidthValueProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(_actualWidthValueProperty, (object)value);
		}
	}

	public double ActualHeightValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(_actualHeightValueProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(_actualHeightValueProperty, (object)value);
		}
	}

	private void OnSourceChanged(DependencyPropertyChangedEventArgs e)
	{
		object oldValue = e.OldValue;
		FrameworkElement val = (FrameworkElement)((oldValue is FrameworkElement) ? oldValue : null);
		object newValue = e.NewValue;
		FrameworkElement val2 = (FrameworkElement)((newValue is FrameworkElement) ? newValue : null);
		if (val != null)
		{
			WeakEventManagerBase<FrameworkElement, SizeChangedEventManager>.RemoveListener(val, this);
		}
		if (val2 != null)
		{
			WeakEventManagerBase<FrameworkElement, SizeChangedEventManager>.AddListener(val2, this);
			ActualHeightValue = val2.ActualHeight;
			ActualWidthValue = val2.ActualWidth;
		}
		else
		{
			ActualHeightValue = 0.0;
			ActualWidthValue = 0.0;
		}
	}

	private void OnSourceSizeChanged(object sender, SizeChangedEventArgs e)
	{
		FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
		if (val != null)
		{
			ActualHeightValue = val.ActualHeight;
			ActualWidthValue = val.ActualWidth;
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if ((object)managerType == typeof(SizeChangedEventManager))
		{
			OnSourceSizeChanged(sender, (SizeChangedEventArgs)e);
			return true;
		}
		return false;
	}

	static ActualSizeProxy()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
	}
}

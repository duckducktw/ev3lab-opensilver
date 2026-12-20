using System;
using System.Windows;
using System.Windows.Data;

namespace NationalInstruments.Core;

public class DependencyPropertyWithDynamicSourceListener : FrameworkElement
{
	private Action _changeAction;

	private DependencyProperty _dependencyProperty;

	private bool _establishingBinding;

	public static readonly DependencyProperty DependencyPropertyWithDynamicSourceListenerDependencyProperty = DependencyProperty.Register("DependencyPropertyWithDynamicSourceListenerDependencyProperty", typeof(object), typeof(DependencyPropertyWithDynamicSourceListener), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
	{
		DependencyPropertyWithDynamicSourceListener dependencyPropertyWithDynamicSourceListener = (DependencyPropertyWithDynamicSourceListener)(object)d;
		if (!dependencyPropertyWithDynamicSourceListener._establishingBinding)
		{
			dependencyPropertyWithDynamicSourceListener._changeAction();
		}
	})));

	public DependencyPropertyWithDynamicSourceListener(DependencyProperty dependencyProperty, DependencyObject source, Action changeAction)
	{
		_dependencyProperty = dependencyProperty;
		_changeAction = changeAction;
		SetSource(source);
	}

	public void SetSource(DependencyObject source)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		_establishingBinding = true;
		((DependencyObject)this).ClearValue(DependencyPropertyWithDynamicSourceListenerDependencyProperty);
		Binding val = new Binding();
		val.Source = source;
		val.Path = new PropertyPath(_dependencyProperty);
		Binding val2 = val;
		((FrameworkElement)this).SetBinding(DependencyPropertyWithDynamicSourceListenerDependencyProperty, val2);
		_establishingBinding = false;
	}

	static DependencyPropertyWithDynamicSourceListener()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
	}
}

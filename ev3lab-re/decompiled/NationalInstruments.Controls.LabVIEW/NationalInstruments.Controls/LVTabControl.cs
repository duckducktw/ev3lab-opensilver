using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls;

[DefaultProperty("SelectedIndex")]
public class LVTabControl : TabControl
{
	private class PropertyAction
	{
		public string PropertyName { get; set; }

		public Action<LVTabItem, object> Action { get; set; }

		public PropertyAction(string name, Action<LVTabItem, object> action)
		{
			PropertyName = name;
			Action = action;
		}
	}

	private PropertyAction[] _propertyActions = new PropertyAction[7]
	{
		new PropertyAction("FontSize", (LVTabItem tab, object value) =>
		{
			((Control)tab).FontSize = (double)value;
		}),
		new PropertyAction("Background", (LVTabItem tab, object value) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			((Control)tab).Background = (Brush)value;
		}),
		new PropertyAction("HeaderForeground", (LVTabItem tab, object value) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			tab.HeaderForeground = (Brush)value;
		}),
		new PropertyAction("UnselectedBrush", (LVTabItem tab, object value) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			tab.UnselectedBrush = (Brush)value;
		}),
		new PropertyAction("BorderBrush", (LVTabItem tab, object value) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			((Control)tab).BorderBrush = (Brush)value;
		}),
		new PropertyAction("FontFamily", (LVTabItem tab, object value) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			((Control)tab).FontFamily = (FontFamily)value;
		}),
		new PropertyAction("FontStretch", (LVTabItem tab, object value) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			((Control)tab).FontStretch = (FontStretch)value;
		})
	};

	private Dictionary<string, Action<LVTabItem, object>> _propertyActionDict = new Dictionary<string, Action<LVTabItem, object>>();

	private List<DependencyPropertyListener> _listeners = new List<DependencyPropertyListener>();

	public static readonly DependencyProperty UnselectedBrushProperty = DependencyProperty.Register("UnselectedBrush", typeof(Brush), typeof(LVTabControl), (PropertyMetadata)null);

	public static readonly DependencyProperty HeaderForegroundProperty = DependencyProperty.Register("HeaderForeground", typeof(Brush), typeof(LVTabControl), new PropertyMetadata((object)new SolidColorBrush(Colors.Black)));

	[Category("Appearance")]
	public Brush UnselectedBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(UnselectedBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UnselectedBrushProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush HeaderForeground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(HeaderForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HeaderForegroundProperty, (object)value);
		}
	}

	public LVTabControl()
	{
		base.DefaultStyleKey = typeof(LVTabControl);
		PropertyAction[] propertyActions = _propertyActions;
		foreach (PropertyAction propertyAction in propertyActions)
		{
			_propertyActionDict.Add(propertyAction.PropertyName, propertyAction.Action);
		}
		SetupListeners();
	}

	private void SetupListeners()
	{
		foreach (DependencyPropertyListener listener in _listeners)
		{
			listener.Changed -= PropertyChanged;
		}
		_listeners.Clear();
		PropertyAction[] propertyActions = _propertyActions;
		foreach (PropertyAction propertyAction in propertyActions)
		{
			DependencyPropertyListener dependencyPropertyListener = new DependencyPropertyListener((DependencyObject)(object)this, propertyAction.PropertyName);
			dependencyPropertyListener.Changed += PropertyChanged;
			_listeners.Add(dependencyPropertyListener);
		}
	}

	private void PropertyChanged(object sender, DependencyPropertyListenerChangedEventArgs e)
	{
		if (!_propertyActionDict.ContainsKey(e.PropertyName))
		{
			return;
		}
		Action<LVTabItem, object> action = _propertyActionDict[e.PropertyName];
		foreach (LVTabItem item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items)
		{
			action(item, e.NewValue);
		}
	}

	static LVTabControl()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
	}
}

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Data;

namespace Expression.Samples.Interactivity.DataHelpers;

public class BindingListener
{
	public delegate void ChangedHandler(object sender, BindingChangedEventArgs e);

	private class DependencyPropertyListener
	{
		private DependencyProperty property;

		private static int index;

		private FrameworkElement target;

		public event EventHandler<BindingChangedEventArgs> Changed;

		public DependencyPropertyListener()
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Expected Obj, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected Obj, but got Unknown
			property = DependencyProperty.RegisterAttached("DependencyPropertyListener" + index++, typeof(object), typeof(DependencyPropertyListener), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleValueChanged));
		}

		private void HandleValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			if (Changed != null)
			{
				Changed(this, new BindingChangedEventArgs(e));
			}
		}

		public void Attach(FrameworkElement element, Binding binding)
		{
			if (target != null)
			{
				throw new Exception("Cannot attach an already attached listener");
			}
			target = element;
			target.SetBinding(property, binding);
		}

		public void Detach()
		{
			((DependencyObject)target).ClearValue(property);
			target = null;
		}

		public void SetValue(object value)
		{
			((DependencyObject)target).SetValue(property, value);
		}
	}

	private static List<DependencyPropertyListener> freeListeners = new List<DependencyPropertyListener>();

	private DependencyPropertyListener listener;

	private ChangedHandler changedHandler;

	private Binding binding;

	private FrameworkElement target;

	private object value;

	public Binding Binding
	{
		get
		{
			return binding;
		}
		set
		{
			binding = value;
			Attach();
		}
	}

	public FrameworkElement Element
	{
		get
		{
			return target;
		}
		set
		{
			target = value;
			Attach();
		}
	}

	public object Value
	{
		get
		{
			return value;
		}
		set
		{
			if (listener != null)
			{
				listener.SetValue(value);
			}
		}
	}

	public BindingListener(ChangedHandler changedHandler)
	{
		this.changedHandler = changedHandler;
	}

	public BindingListener()
	{
	}

	private void Attach()
	{
		Detach();
		if (target != null && binding != null)
		{
			listener = GetListener();
			listener.Attach(target, binding);
		}
	}

	private void Detach()
	{
		if (listener != null)
		{
			ReturnListener();
		}
	}

	private DependencyPropertyListener GetListener()
	{
		DependencyPropertyListener result;
		if (freeListeners.Count != 0)
		{
			result = freeListeners[freeListeners.Count - 1];
			freeListeners.RemoveAt(freeListeners.Count - 1);
			return result;
		}
		result = new DependencyPropertyListener();
		result.Changed += HandleValueChanged;
		return result;
	}

	private void ReturnListener()
	{
		listener.Changed -= HandleValueChanged;
		freeListeners.Add(listener);
		listener = null;
	}

	private void HandleValueChanged(object sender, BindingChangedEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		DependencyPropertyChangedEventArgs eventArgs = e.EventArgs;
		value = eventArgs.NewValue;
		if (changedHandler != null)
		{
			changedHandler(this, e);
		}
	}
}

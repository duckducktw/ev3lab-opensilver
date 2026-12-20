using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class GraphComponentObserver<T> : IGraphComponentObserver where T : class
{
	private readonly IGraphBase _privateBackingFieldForProperty_GraphParent;

	private T _privateBackingFieldForProperty_Component;

	private bool _privateBackingFieldForProperty_IsValid;

	private EventHandler<ObservedChangeEventArgs> _privateBackingFieldForEvent_Change;

	private readonly DependencyPropertyListener[] _componentPropertyListeners;

	public IGraphBase GraphParent => _privateBackingFieldForProperty_GraphParent;

	protected T Component
	{
		get
		{
			return _privateBackingFieldForProperty_Component;
		}
		set
		{
			value.GuardParam("value").NotNull();
			if (!EqualityComparer<T>.Default.Equals(_privateBackingFieldForProperty_Component, value))
			{
				T privateBackingFieldForProperty_Component = _privateBackingFieldForProperty_Component;
				_privateBackingFieldForProperty_Component = value;
				ComponentChanged(privateBackingFieldForProperty_Component);
			}
		}
	}

	public bool IsValid
	{
		get
		{
			return _privateBackingFieldForProperty_IsValid;
		}
		protected set
		{
			if (!EqualityComparer<bool>.Default.Equals(_privateBackingFieldForProperty_IsValid, value))
			{
				bool privateBackingFieldForProperty_IsValid = _privateBackingFieldForProperty_IsValid;
				_privateBackingFieldForProperty_IsValid = value;
				IsValidChanged(privateBackingFieldForProperty_IsValid);
			}
		}
	}

	public event EventHandler<ObservedChangeEventArgs> Change
	{
		add
		{
			_privateBackingFieldForEvent_Change = (EventHandler<ObservedChangeEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_Change, value);
		}
		remove
		{
			_privateBackingFieldForEvent_Change = (EventHandler<ObservedChangeEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_Change, value);
		}
	}

	private GraphComponentObserver(IGraphBase graphParent)
	{
		graphParent.GuardParam("graphParent").NotNull();
		_privateBackingFieldForProperty_GraphParent = graphParent;
	}

	protected virtual void OnChange(ObservedChangeEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<ObservedChangeEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_Change, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	protected GraphComponentObserver(IGraphBase graphParent, T component, params string[] componentProperties)
		: this(graphParent)
	{
		DependencyObject value = component.GuardParam("component").NotNull().Is<DependencyObject>()
			.Value;
		componentProperties.GuardParam("componentProperties").NotNull().NoNullElements();
		Component = component;
		_componentPropertyListeners = new DependencyPropertyListener[componentProperties.Length];
		for (int i = 0; i < _componentPropertyListeners.Length; i++)
		{
			DependencyPropertyListener dependencyPropertyListener = CreateListener(value, componentProperties[i]);
			dependencyPropertyListener.Changed += OnComponentPropertyChanged;
			_componentPropertyListeners[i] = dependencyPropertyListener;
		}
	}

	public override string ToString()
	{
		T component = Component;
		return component.ToString();
	}

	protected virtual void OnComponentChanged(T oldValue, T newValue)
	{
		DependencyObject dependencyObject = newValue.AssertType<DependencyObject>(new string[0]);
		for (int i = 0; i < _componentPropertyListeners.Length; i++)
		{
			DependencyPropertyListener dependencyPropertyListener = _componentPropertyListeners[i];
			dependencyPropertyListener.Changed -= OnComponentPropertyChanged;
			dependencyPropertyListener = CreateListener(dependencyObject, dependencyPropertyListener.PropertyName);
			dependencyPropertyListener.Changed += OnComponentPropertyChanged;
			_componentPropertyListeners[i] = dependencyPropertyListener;
		}
		OnObserverPropertyChanged("Value");
	}

	protected virtual void OnObserverPropertyChanged(string propertyName)
	{
		ObservedChangeEventArgs e = new ObservedChangeEventArgs(propertyName, isObserverProperty: true);
		OnChange(e);
	}

	protected virtual void OnComponentPropertyChanged(string propertyName, object oldValue, object newValue)
	{
		ObservedChangeEventArgs e = new ObservedChangeEventArgs(propertyName, isObserverProperty: false);
		OnChange(e);
	}

	protected virtual void OnEvent(string memberName, EventArgs eventArgs)
	{
		ObservedChangeEventArgs e = new ObservedChangeEventArgs(memberName, eventArgs);
		OnChange(e);
	}

	private static DependencyPropertyListener CreateListener(DependencyObject dependencyObject, string propertyName)
	{
		DependencyPropertyListener dependencyPropertyListener = new DependencyPropertyListener(dependencyObject, propertyName);
		dependencyPropertyListener.OnlyReferenceChanges = true;
		return dependencyPropertyListener;
	}

	private void OnComponentPropertyChanged(object sender, DependencyPropertyListenerChangedEventArgs e)
	{
		OnComponentPropertyChanged(e.PropertyName, e.OldValue, e.NewValue);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void IsValidChanged(bool oldValue)
	{
		OnObserverPropertyChanged("IsValid");
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void ComponentChanged(T oldValue)
	{
		if (_componentPropertyListeners != null)
		{
			OnComponentChanged(oldValue, Component);
		}
	}
}

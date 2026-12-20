using System;
using System.Collections.Generic;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Internal;

internal sealed class ValueObserver<TData> : IValueObserver<TData> where TData : class
{
	private readonly IOpMultiSample<TData> _descriptor;

	private readonly Trait _decomposeOption;

	private readonly Func<TData, EventHandler, object> _subscribe;

	private readonly Action<TData, object> _unsubscribe;

	private object _subscriptionToken;

	private TData _value;

	public TData ObservedValue
	{
		get
		{
			return _value;
		}
		set
		{
			if (!object.ReferenceEquals(_value, value))
			{
				RegisterEvent(_value, value);
				_value = value;
			}
		}
	}

	public Trait DecomposeOption => _decomposeOption;

	public event EventHandler<ObservedValueChangedEventArgs> ObservedValueChanged;

	public ValueObserver(IOpMultiSample<TData> descriptor, Trait decomposeOption, Func<TData, EventHandler, object> subscribe, Action<TData, object> unsubscribe)
	{
		_descriptor = descriptor;
		_decomposeOption = decomposeOption;
		_subscribe = subscribe;
		_unsubscribe = unsubscribe;
	}

	public override string ToString()
	{
		return GetType().GetDisplayName();
	}

	private void RegisterEvent(TData oldValue, TData newValue)
	{
		if (_subscriptionToken != null)
		{
			_unsubscribe(oldValue, _subscriptionToken);
			_subscriptionToken = null;
		}
		if (newValue != null)
		{
			_subscriptionToken = _subscribe(newValue, OnValueChanged);
		}
	}

	private void OnValueChanged(object sender, EventArgs e)
	{
		EventHandler<ObservedValueChangedEventArgs> observedValueChanged = ObservedValueChanged;
		if (observedValueChanged != null)
		{
			IList<IBuffer> buffers = _descriptor.Decompose(_value, _decomposeOption);
			ObservedValueChangedEventArgs e2 = new ObservedValueChangedEventArgs(buffers);
			observedValueChanged(this, e2);
		}
	}
}

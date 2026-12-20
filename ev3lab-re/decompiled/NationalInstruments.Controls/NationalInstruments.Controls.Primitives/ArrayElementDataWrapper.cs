using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class ArrayElementDataWrapper : INotifyPropertyChanged
{
	public const string ValuePropertyName = "Value";

	public const string IsAllocatedPropertyName = "IsAllocated";

	private readonly ArrayElementIndex _privateBackingFieldForProperty_Index;

	private object _privateBackingFieldForProperty_Value;

	private bool _privateBackingFieldForProperty_IsAllocated;

	private PropertyChangedEventHandler _privateBackingFieldForEvent_PropertyChanged;

	public ArrayElementIndex Index => _privateBackingFieldForProperty_Index;

	public object Value
	{
		get
		{
			return _privateBackingFieldForProperty_Value;
		}
		set
		{
			if (!EqualityComparer<object>.Default.Equals(_privateBackingFieldForProperty_Value, value))
			{
				_privateBackingFieldForProperty_Value = value;
				OnPropertyChanged("Value");
			}
		}
	}

	public bool IsAllocated
	{
		get
		{
			return _privateBackingFieldForProperty_IsAllocated;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_privateBackingFieldForProperty_IsAllocated, value))
			{
				_privateBackingFieldForProperty_IsAllocated = value;
				OnPropertyChanged("IsAllocated");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			_privateBackingFieldForEvent_PropertyChanged = (PropertyChangedEventHandler)Delegate.Combine(_privateBackingFieldForEvent_PropertyChanged, value);
		}
		remove
		{
			_privateBackingFieldForEvent_PropertyChanged = (PropertyChangedEventHandler)Delegate.Remove(_privateBackingFieldForEvent_PropertyChanged, value);
		}
	}

	public ArrayElementDataWrapper(ArrayElementIndex index)
	{
		index.GuardParam("index").NotNull();
		_privateBackingFieldForProperty_Index = index;
	}

	private void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		PropertyChangedEventHandler propertyChangedEventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_PropertyChanged, null, null);
		if (!object.ReferenceEquals(propertyChangedEventHandler, null))
		{
			propertyChangedEventHandler(this, e);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the PropertyChanged event.")]
	private void OnPropertyChanged(string propertyName)
	{
		PropertyChangedEventArgs e = new PropertyChangedEventArgs(propertyName);
		OnPropertyChanged(e);
	}

	public ArrayElementDataWrapper(ArrayElementIndex index, object value, bool isAllocated)
		: this(index)
	{
		Value = value;
		IsAllocated = isAllocated;
	}

	public override string ToString()
	{
		return "{0}: Index={1}, Value={2}, IsAllocated={3}".FormatWithCurrentCulture(GetType().Name, Index, Value, IsAllocated);
	}
}

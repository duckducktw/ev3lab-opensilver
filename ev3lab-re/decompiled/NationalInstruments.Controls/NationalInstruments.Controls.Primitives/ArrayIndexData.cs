using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows.Controls;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class ArrayIndexData : INotifyPropertyChanged
{
	public const string IndexPropertyName = "Index";

	private readonly Control _privateBackingFieldForProperty_Parent;

	private int _privateBackingFieldForProperty_Index;

	private PropertyChangedEventHandler _privateBackingFieldForEvent_PropertyChanged;

	public Control Parent => _privateBackingFieldForProperty_Parent;

	public int Index
	{
		get
		{
			return _privateBackingFieldForProperty_Index;
		}
		set
		{
			value.GuardParam("value").Satisfies(value >= 0, "Value must be greater than or equal to zero.", new object[0]);
			if (!EqualityComparer<int>.Default.Equals(_privateBackingFieldForProperty_Index, value))
			{
				_privateBackingFieldForProperty_Index = value;
				OnPropertyChanged("Index");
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

	public ArrayIndexData(Control parent)
	{
		_privateBackingFieldForProperty_Parent = parent;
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

	public override string ToString()
	{
		return "{0}: {1}={2}".FormatWithCurrentCulture(GetType().Name, "Index", Index);
	}
}

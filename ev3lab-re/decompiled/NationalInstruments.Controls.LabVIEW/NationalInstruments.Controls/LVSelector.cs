using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

[DefaultProperty("Value")]
public class LVSelector<T> : Control
{
	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Needs to be a dependencyproperty")]
	public static readonly DependencyProperty IndexProperty = DependencyProperty.Register("Index", typeof(int), typeof(LVSelector<T>), new PropertyMetadata((PropertyChangedCallback)IndexChangedCallback));

	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "Standard property name")]
	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Needs to be a dependencyproperty")]
	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(T), typeof(LVSelector<T>), new PropertyMetadata((PropertyChangedCallback)ValueChangedCallback));

	private RingDict _ringValues = new RingDict();

	private ReadOnlyCollection<string> _ringNames;

	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "This is the naming convention for dependecy properties")]
	[Category("Value")]
	public int Index
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(IndexProperty);
		}
		set
		{
			if (value != Index)
			{
				if (_ringNames != null && value >= 0 && value < _ringNames.Count)
				{
					((DependencyObject)this).SetValue(IndexProperty, (object)value);
				}
				else
				{
					((DependencyObject)this).SetValue(IndexProperty, (object)(-1));
				}
			}
		}
	}

	[Category("Value")]
	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "Standard property name")]
	public T Value
	{
		get
		{
			return (T)((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Needs to be set in derived classes")]
	protected RingDict RingValues
	{
		get
		{
			return _ringValues;
		}
		set
		{
			if (value != null && value.Count > 0)
			{
				object obj = value.Values.First();
				if ((object)obj.GetType() != typeof(T))
				{
					_ringValues.Clear();
					{
						foreach (KeyValuePair<string, object> item in value)
						{
							try
							{
								T val = (T)Convert.ChangeType(item.Value, typeof(T), CultureInfo.CurrentCulture);
								_ringValues.Add(item.Key, val);
							}
							catch (FormatException)
							{
								_ringValues.Add(item.Key, default(T));
							}
						}
						return;
					}
				}
				_ringValues = value;
			}
			else
			{
				_ringValues = value;
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Needs to be set in derived classes")]
	protected ReadOnlyCollection<string> RingNames
	{
		get
		{
			return _ringNames;
		}
		set
		{
			_ringNames = value;
		}
	}

	public event EventHandler<RingValueChangedEventArgs<T>> ValueChanged;

	private static void IndexChangedCallback(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		LVSelector<T> lVSelector = (LVSelector<T>)(object)obj;
		lVSelector.OnIndexChanged((int)e.NewValue);
	}

	public void OnIndexChanged(int newIndex)
	{
		T value = Value;
		if (_ringNames != null && newIndex >= 0 && newIndex < _ringNames.Count)
		{
			Value = (T)RingValues[RingNames[newIndex]];
			OnIndexSet(newIndex);
			T value2 = Value;
			OnValueChanged(value, value2);
		}
	}

	protected virtual void OnIndexSet(int newIndex)
	{
	}

	private static void ValueChangedCallback(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		LVSelector<T> lVSelector = (LVSelector<T>)(object)obj;
		lVSelector.OnValueChanged((T)e.NewValue);
	}

	public void OnValueChanged(T newValue)
	{
		if (_ringNames == null || RingValues == null)
		{
			return;
		}
		foreach (KeyValuePair<string, object> ringValue in RingValues)
		{
			if (ringValue.Value.Equals(newValue))
			{
				Index = _ringNames.IndexOf(ringValue.Key);
				break;
			}
		}
	}

	protected virtual void OnValueChanged(T oldValue, T newValue)
	{
		if (ValueChanged != null)
		{
			RingValueChangedEventArgs<T> e = new RingValueChangedEventArgs<T>();
			e.OldValue = oldValue;
			e.NewValue = newValue;
			ValueChanged(this, e);
		}
	}

	static LVSelector()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
	}
}

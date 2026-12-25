using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace NationalInstruments.X3.Plugins;

public abstract class NotifyingProperty : INotifyPropertyChanged
{
	public string Name { get; set; }

	public Type Type { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public abstract object Get(PropertyGetOptions? getOptions);

	public abstract void Set(object val, PropertySetOptions? setOptions);

	protected void OnPropertyChanged()
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(Name));
		}
	}
}
public class NotifyingProperty<T> : NotifyingProperty
{
	protected T Value;

	protected bool HasValue;

	private readonly Dictionary<object, HashSet<string>> childPropertyNames;

	protected virtual PropertyGetOptions DefaultGetOptions => PropertyGetOptions.None;

	protected virtual PropertySetOptions DefaultSetOptions => PropertySetOptions.None;

	public event NotifyingPropertyChangedEvent<T> NotifyingPropertyChanged;

	public NotifyingProperty(string name)
	{
		childPropertyNames = new Dictionary<object, HashSet<string>>();
		Name = name;
		Type = typeof(T);
	}

	public override void Set(object newVal, PropertySetOptions? setOptions)
	{
		SetCore((T)newVal, setOptions);
	}

	protected virtual void SetCore(T newVal, PropertySetOptions? setOptions)
	{
		PropertySetOptions propertySetOptions = setOptions ?? DefaultSetOptions;
		object obj = Value;
		if (propertySetOptions.HasFlag(PropertySetOptions.AlwaysNotifyOnSet) || !object.Equals(obj, newVal))
		{
			if (propertySetOptions.HasFlag(PropertySetOptions.Observe))
			{
				Unsubscribe(obj, Name);
			}
			Value = newVal;
			HasValue = true;
			if (propertySetOptions.HasFlag(PropertySetOptions.Observe))
			{
				Subscribe(newVal, Name);
			}
			OnPropertyChanged();
			OnNotifyingPropertyChanged((T)obj, newVal);
		}
	}

	public override object Get(PropertyGetOptions? getOptions)
	{
		return GetCore(getOptions);
	}

	protected virtual T GetCore(PropertyGetOptions? getOptions)
	{
		PropertyGetOptions propertyGetOptions = getOptions ?? DefaultGetOptions;
		if (propertyGetOptions.HasFlag(PropertyGetOptions.ThrowIfNotSet) && !HasValue)
		{
			throw new ArgumentException($"Specified property '{Name}' does not have a value.", "propertyExpression");
		}
		return Value;
	}

	protected virtual void Subscribe(object child, string propertyName)
	{
		INotifyCollectionChanged notifyCollectionChanged = child as INotifyCollectionChanged;
		IEnumerable enumerable = child as IEnumerable;
		if (child is INotifyPropertyChanged child2)
		{
			SubscribeLeafChild(child2, propertyName);
		}
		if (enumerable != null)
		{
			foreach (INotifyPropertyChanged item in from o in enumerable.OfType<INotifyPropertyChanged>()
				where o != null
				select o)
			{
				SubscribeLeafChild(item, propertyName);
			}
		}
		if (notifyCollectionChanged != null)
		{
			notifyCollectionChanged.CollectionChanged += OnChildCollectionChanged;
		}
	}

	private void SubscribeLeafChild(INotifyPropertyChanged child, string propertyName)
	{
		if (!childPropertyNames.TryGetValue(child, out var value))
		{
			childPropertyNames.Add(child, value = new HashSet<string>());
		}
		value.Add(propertyName);
	}

	protected virtual void Unsubscribe(object child, string propertyName)
	{
		INotifyCollectionChanged notifyCollectionChanged = child as INotifyCollectionChanged;
		IEnumerable enumerable = child as IEnumerable;
		if (child is INotifyPropertyChanged child2)
		{
			UnsubscribeLeafChild(child2, propertyName);
		}
		if (enumerable != null)
		{
			foreach (INotifyPropertyChanged item in from o in enumerable.OfType<INotifyPropertyChanged>()
				where o != null
				select o)
			{
				UnsubscribeLeafChild(item, propertyName);
			}
		}
		if (notifyCollectionChanged != null)
		{
			notifyCollectionChanged.CollectionChanged -= OnChildCollectionChanged;
		}
	}

	private void UnsubscribeLeafChild(INotifyPropertyChanged child, string propertyName)
	{
		if (childPropertyNames.TryGetValue(child, out var value))
		{
			value.Remove(propertyName);
		}
	}

	protected virtual void OnChildCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			foreach (INotifyPropertyChanged item in from o in e.OldItems.OfType<INotifyPropertyChanged>()
				where o != null
				select o)
			{
				item.UnsubscribeWeak(OnChildChanged);
			}
		}
		if (e.NewItems == null)
		{
			return;
		}
		foreach (INotifyPropertyChanged item2 in from o in e.NewItems.OfType<INotifyPropertyChanged>()
			where o != null
			select o)
		{
			item2.SubscribeWeak(OnChildChanged);
		}
	}

	protected virtual void OnChildChanged(object sender, PropertyChangedEventArgs e)
	{
		foreach (string item in childPropertyNames[sender])
		{
			_ = item;
			OnPropertyChanged();
		}
	}

	protected virtual void OnNotifyingPropertyChanged(T oldVal, T newVal)
	{
		if (NotifyingPropertyChanged != null)
		{
			NotifyingPropertyChanged(this, new NotifyingPropertyChangedArgs<T>(oldVal, newVal));
		}
	}
}

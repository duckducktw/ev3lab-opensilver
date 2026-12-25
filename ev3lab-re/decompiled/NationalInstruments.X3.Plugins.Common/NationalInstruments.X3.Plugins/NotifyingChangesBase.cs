using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace NationalInstruments.X3.Plugins;

public abstract class NotifyingChangesBase : INotifyPropertyChanged
{
	protected Dictionary<string, NotifyingProperty> NotifyingProperties;

	public event PropertyChangedEventHandler PropertyChanged;

	protected NotifyingChangesBase()
	{
		Initialize();
	}

	private void Initialize()
	{
		NotifyingProperties = new Dictionary<string, NotifyingProperty>();
	}

	public virtual T Get<T>(Expression<Func<object, T>> propertyExpression, PropertyGetOptions? options = null)
	{
		string name = ((MemberExpression)propertyExpression.Body).Member.Name;
		if (NotifyingProperties.ContainsKey(name))
		{
			return (T)NotifyingProperties[name].Get(options);
		}
		return (T)CreatePropertyAndSubscribe<T>(name).Get(options);
	}

	public virtual void Set<T>(Expression<Func<object, T>> propertyExpression, T value, PropertySetOptions? options = null)
	{
		string name = ((MemberExpression)propertyExpression.Body).Member.Name;
		if (NotifyingProperties.ContainsKey(name))
		{
			NotifyingProperties[name].Set(value, options);
		}
		else
		{
			CreatePropertyAndSubscribe<T>(name).Set(value, options);
		}
	}

	private NotifyingProperty CreatePropertyAndSubscribe<T>(string propertyName)
	{
		NotifyingProperty notifyingProperty = OnCreateProperty<T>(propertyName);
		NotifyingProperties.Add(propertyName, notifyingProperty);
		notifyingProperty.SubscribeWeak(OnChanged);
		return notifyingProperty;
	}

	protected virtual NotifyingProperty OnCreateProperty<T>(string propertyName)
	{
		return new NotifyingProperty<T>(propertyName);
	}

	public virtual void OnChanged(object sender, PropertyChangedEventArgs e)
	{
		OnPropertyChanged(e.PropertyName);
	}

	public IEnumerable<NotifyingProperty> GetNotifyingProperties(bool declaredOnly = false)
	{
		Type type = GetType();
		return (from f in type.GetFields()
			where (object)f.FieldType == typeof(NotifyingProperty)
			select f.GetValue(this) as NotifyingProperty).ToArray();
	}

	protected virtual void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	protected virtual void OnPropertyChanged<T>(Expression<Func<object, T>> propertyExpression)
	{
		string name = ((MemberExpression)propertyExpression.Body).Member.Name;
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}
}

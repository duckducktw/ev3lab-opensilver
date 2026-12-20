using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public abstract class DataContext : INotifyPropertyChanged, IDataContext
{
	private readonly List<IBindableData> _bindableData = new List<IBindableData>();

	private PropertyChangedEventHandler _propertyChangedHandler;

	private object _lock = new object();

	private string _name;

	public string Name
	{
		get
		{
			if (_name == null)
			{
				if (GetType().GetCustomAttributes(typeof(VIInfoAttribute), inherit: false).FirstOrDefault() is VIInfoAttribute vIInfoAttribute)
				{
					_name = vIInfoAttribute.VIName;
				}
				else
				{
					string name = GetType().Name;
					if (name.EndsWith("DataContext", StringComparison.Ordinal))
					{
						_name = name.Substring(0, name.Length - "DataContext".Length);
					}
				}
			}
			return _name;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			lock (_lock)
			{
				int num = ((_propertyChangedHandler != null) ? _propertyChangedHandler.GetInvocationList().Count() : 0);
				_propertyChangedHandler = (PropertyChangedEventHandler)Delegate.Combine(_propertyChangedHandler, value);
				if (num == 0 && _propertyChangedHandler.GetInvocationList().Count() == 1)
				{
					DataContextMonitor.Register(this);
				}
			}
		}
		remove
		{
			lock (_lock)
			{
				int num = ((_propertyChangedHandler != null) ? _propertyChangedHandler.GetInvocationList().Count() : 0);
				_propertyChangedHandler = (PropertyChangedEventHandler)Delegate.Remove(_propertyChangedHandler, value);
				if (num == 1 && (_propertyChangedHandler == null || _propertyChangedHandler.GetInvocationList().Count() == 0))
				{
					DataContextMonitor.Unregister(this);
				}
			}
		}
	}

	protected void AddBindableData(IBindableData bindableData)
	{
		_bindableData.Add(bindableData);
	}

	public void FireDataContextChangedEvents()
	{
		PropertyChangedEventHandler propertyChangedHandler = _propertyChangedHandler;
		foreach (IBindableData bindableDatum in _bindableData)
		{
			if (bindableDatum.ShouldUpdateBinding() && propertyChangedHandler != null)
			{
				try
				{
					propertyChangedHandler(this, new PropertyChangedEventArgs(bindableDatum.Name));
				}
				catch (Exception)
				{
				}
			}
		}
	}
}

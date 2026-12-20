using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Shell;

public class PropertyIdentifierDataModel : INotifyPropertyChanged, IWeakEventListener
{
	private class InnerPropertyIdentifierDataModelCreator : PropertyIdentifierDataModelCreator
	{
		protected override PropertyIdentifierDataModel ConstructDataModel(IEnumerable<XamlElement> models, PropertyIdentifier property, Type propertyType, bool startTransaction)
		{
			return new PropertyIdentifierDataModel(models, property, propertyType, null, startTransaction, startTransaction);
		}
	}

	private readonly PropertyIdentifier _identifier;

	private readonly string _propertyDisplayName;

	private object _computedValue;

	private HashSet<object> _distinctValues;

	private bool _isMixed;

	private bool _valuesDirty;

	private bool _inUpdate;

	private Type _propertyType;

	private bool _startTransaction;

	private bool _catchExceptions;

	private bool _dirtyingTransaction;

	private static readonly PropertyIdentifierDataModelCreator _creator = new InnerPropertyIdentifierDataModelCreator();

	public Type PropertyType => _propertyType;

	public PropertyIdentifier Identifier => _identifier;

	public bool DirtyingTransaction
	{
		get
		{
			return _dirtyingTransaction;
		}
		set
		{
			_dirtyingTransaction = value;
		}
	}

	public bool IsMixed
	{
		get
		{
			UpdatePropertyValueIfNeeded();
			return _isMixed;
		}
	}

	public object Value
	{
		get
		{
			UpdatePropertyValueIfNeeded();
			return _computedValue;
		}
		set
		{
			if (IsMixed || !object.Equals(value, Value))
			{
				SetValueOnAllElementsAndNotify(value);
			}
		}
	}

	public IEnumerable<object> DistinctValues
	{
		get
		{
			UpdatePropertyValueIfNeeded();
			return _distinctValues;
		}
	}

	public IEnumerable<XamlElement> Models { get; private set; }

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	protected PropertyIdentifierDataModel(IEnumerable<XamlElement> models, PropertyIdentifier property)
		: this(models, property, null, null, startTransactions: true, catchExceptions: true)
	{
	}

	protected PropertyIdentifierDataModel(IEnumerable<XamlElement> models, PropertyIdentifier property, Type propertyType, string propertyDisplayName)
		: this(models, property, propertyType, propertyDisplayName, startTransactions: true, catchExceptions: true)
	{
	}

	protected PropertyIdentifierDataModel(IEnumerable<XamlElement> models, PropertyIdentifier property, Type propertyType, string propertyDisplayName, bool startTransactions, bool catchExceptions)
	{
		_startTransaction = startTransactions;
		_catchExceptions = catchExceptions;
		Models = models;
		_identifier = property;
		_propertyType = propertyType;
		_propertyDisplayName = propertyDisplayName ?? property.ToString();
		_valuesDirty = true;
		_dirtyingTransaction = true;
		RegisterForChanges();
	}

	private void RegisterForChanges()
	{
		foreach (XamlElement model in Models)
		{
			PropertyChangedEventManager.AddListener(model, this, _identifier.Name);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "TODO")]
	protected void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private void RaisePropertiesChanged()
	{
		RaisePropertyChanged("IsMixed");
		RaisePropertyChanged("Value");
		RaisePropertyChanged("DistinctValues");
		RaisePropertiesChangedCore();
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "TODO")]
	protected virtual void RaisePropertiesChangedCore()
	{
	}

	protected void SetValueOnAllElementsAndNotify(object value)
	{
		SetValueOnAllElementsAndNotify(_propertyDisplayName, value);
	}

	protected void SetValueOnAllElementsAndNotify(string propertyDisplayName, object value)
	{
		value = ModifyValueBeforeValueSetOnAllElements(value);
		_inUpdate = true;
		_valuesDirty = true;
		try
		{
			ITransactionManager transactionManager = Models.Select((XamlElement m) => m.TransactionManager).WhereNotNull().FirstOrDefault();
			if (transactionManager != null)
			{
				if (_startTransaction)
				{
					if (DirtyingTransaction)
					{
						using IActiveTransaction activeTransaction = transactionManager.BeginTransaction("Changed " + propertyDisplayName, TransactionPurpose.User);
						SetValueOnAllElementsCore(value);
						activeTransaction.Commit();
					}
					else
					{
						using IActiveTransaction activeTransaction2 = transactionManager.BeginTransaction("Changed " + propertyDisplayName, TransactionPurpose.UserNonDirtying);
						SetValueOnAllElementsCore(value);
						activeTransaction2.Commit();
					}
				}
				else
				{
					using IActiveTransaction activeTransaction3 = transactionManager.BeginTransaction("setting value", TransactionPurpose.User);
					SetValueOnAllElementsCore(value);
					activeTransaction3.Commit();
				}
			}
		}
		catch (ArgumentException)
		{
			if (!_catchExceptions)
			{
				throw;
			}
		}
		finally
		{
			_inUpdate = false;
		}
		RaisePropertiesChanged();
	}

	private void SetValueOnAllElementsCore(object value)
	{
		foreach (XamlElement model in Models)
		{
			SetValueOnOneElement(model, value);
		}
	}

	protected virtual void SetValueOnOneElement(XamlElement model, object value)
	{
		model.SetValueProperty(_identifier, value);
	}

	protected virtual object GetValueOnOneElement(XamlElement model)
	{
		return model.GetValueProperty(_identifier);
	}

	protected virtual object ModifyValueBeforeValueSetOnAllElements(object value)
	{
		return value;
	}

	protected void UpdatePropertyValueIfNeeded()
	{
		if (!_valuesDirty)
		{
			return;
		}
		object obj = null;
		HashSet<object> hashSet = new HashSet<object>();
		foreach (XamlElement model in Models)
		{
			obj = GetValueOnOneElement(model);
			hashSet.Add(obj);
		}
		_distinctValues = hashSet;
		_isMixed = _distinctValues.Count != 1;
		_computedValue = (_isMixed ? null : obj);
		UpdatePropertyValueIfNeededCore();
		_valuesDirty = false;
	}

	protected virtual void UpdatePropertyValueIfNeededCore()
	{
	}

	public virtual bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == _identifier.Name && !_inUpdate)
			{
				_valuesDirty = true;
				RaisePropertiesChanged();
			}
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public static PropertyIdentifierDataModelCreator GetCreator()
	{
		return _creator;
	}
}

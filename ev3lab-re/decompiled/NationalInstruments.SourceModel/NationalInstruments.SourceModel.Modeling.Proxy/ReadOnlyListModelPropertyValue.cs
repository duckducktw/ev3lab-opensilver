using System;
using System.Collections;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class ReadOnlyListModelPropertyValue : PropertyValue, IWeakEventListener
{
	private readonly IPropertyEdit _target;

	private readonly ListModelPropertyValueCollection _propertyValues;

	private readonly ListModelElement _sourceList;

	private readonly PropertyValueSource _valueSource;

	public override bool IsMixed => false;

	public override PropertyValueSource PropertyValueSource => _valueSource;

	public override bool IsCollection => true;

	public override PropertyValueCollection Collection => _propertyValues;

	internal IList Values => _sourceList.ObjectEnumerator.ToList();

	public ReadOnlyListModelPropertyValue(IPropertyEdit target, PropertyEntry parent, ListModelElement sourceList, PropertyValueSource valueSource)
		: base(parent)
	{
		_target = target;
		_propertyValues = new ListModelPropertyValueCollection(this);
		_sourceList = sourceList;
		_valueSource = valueSource;
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(_sourceList, this);
	}

	private void OnSourceListCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		NotifyCollectionChangedEventArgs e2;
		if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
		}
		else if (e.Action == NotifyCollectionChangedAction.Replace)
		{
			e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, Values[e.NewStartingIndex], ((XamlElement)e.OldItems[0]).ProxiedObject, e.NewStartingIndex);
		}
		else if (e.Action == NotifyCollectionChangedAction.Add)
		{
			e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, Values[e.NewStartingIndex], e.NewStartingIndex);
		}
		else
		{
			if (e.Action != NotifyCollectionChangedAction.Remove)
			{
				throw new NotSupportedException();
			}
			e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, ((XamlElement)e.OldItems[0]).ProxiedObject, e.OldStartingIndex);
		}
		_propertyValues.ForwardCollectionChange(e2);
	}

	protected override object GetValueCore()
	{
		return _propertyValues.AsEnumerable();
	}

	protected override void SetValueCore(object value)
	{
		throw new InvalidOperationException();
	}

	internal void ReplaceElement(object value, int index)
	{
		IPropertyEditContext propertyEditContext = BeginEdit();
		try
		{
			_target.ReplaceElement(Parent, index, value);
			propertyEditContext.Commit();
		}
		catch
		{
			propertyEditContext.Rollback();
			throw;
		}
	}

	internal void RemoveAt(int index)
	{
		IPropertyEditContext propertyEditContext = BeginEdit();
		try
		{
			_target.RemoveElement(Parent, index);
			propertyEditContext.Commit();
		}
		catch
		{
			propertyEditContext.Rollback();
			throw;
		}
	}

	internal void AddElement(object value)
	{
		IPropertyEditContext propertyEditContext = BeginEdit();
		try
		{
			_target.InsertElement(Parent, Values.Count, value);
			propertyEditContext.Commit();
		}
		catch
		{
			propertyEditContext.Rollback();
			throw;
		}
	}

	private IPropertyEditContext BeginEdit()
	{
		IPropertyEditContext propertyEditContext = _target.GetPropertyEditContext();
		propertyEditContext.BeginEdit();
		return propertyEditContext;
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			OnSourceListCollectionChanged(this, (NotifyCollectionChangedEventArgs)e);
			return true;
		}
		return false;
	}
}

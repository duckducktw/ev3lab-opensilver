using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public abstract class XamlElementViewModelCollection : INotifyCollectionChanged, IEnumerable<XamlElementViewModel>, IEnumerable, IWeakEventListener
{
	private ListModelElement _sourceList;

	private List<XamlElementViewModel> _elementViews = new List<XamlElementViewModel>();

	private CollectionPropertyViewModel _owningViewModel;

	public CollectionPropertyViewModel Owner => _owningViewModel;

	protected ListModelElement Source
	{
		get
		{
			return _sourceList;
		}
		set
		{
			if (_sourceList != null)
			{
				WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(_sourceList, this);
			}
			_sourceList = value;
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(_sourceList, this);
			Reset();
		}
	}

	protected List<XamlElementViewModel> ElementViews => _elementViews;

	public XamlElementViewModel this[int index] => _elementViews[index];

	public int Count => _elementViews.Count;

	public event NotifyCollectionChangedEventHandler CollectionChanged;

	protected XamlElementViewModelCollection(CollectionPropertyViewModel owner)
	{
		_owningViewModel = owner;
	}

	private void OnSourceListCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
			HandleSourceAddItem(e);
			break;
		case NotifyCollectionChangedAction.Remove:
			HandleSourceRemoveItem(e);
			break;
		case NotifyCollectionChangedAction.Replace:
			HandleSourceReplaceItem(e);
			break;
		default:
			Reset();
			break;
		}
	}

	private void HandleSourceReplaceItem(NotifyCollectionChangedEventArgs e)
	{
		for (int i = 0; i < e.OldItems.Count; i++)
		{
			int index = i + e.NewStartingIndex;
			XamlElementViewModel xamlElementViewModel = _elementViews[index];
			XamlElementViewModel xamlElementViewModel2 = CreateViewModel((XamlElement)e.NewItems[i]);
			_elementViews[index] = xamlElementViewModel2;
			OnViewModelRemoved(xamlElementViewModel);
			NotifyCollectionChangedEventArgs e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, xamlElementViewModel2, xamlElementViewModel, index);
			RaiseCollectionChanged(e2);
		}
	}

	private void HandleSourceAddItem(NotifyCollectionChangedEventArgs e)
	{
		int newStartingIndex = e.NewStartingIndex;
		IList newItems = e.NewItems;
		int num = newStartingIndex;
		foreach (XamlElement item in newItems)
		{
			XamlElementViewModel xamlElementViewModel = CreateViewModel(item);
			_elementViews.Insert(num, xamlElementViewModel);
			NotifyCollectionChangedEventArgs e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, xamlElementViewModel, num);
			RaiseCollectionChanged(e2);
			num++;
		}
	}

	private void HandleSourceRemoveItem(NotifyCollectionChangedEventArgs e)
	{
		IList oldItems = e.OldItems;
		for (int i = 0; i < oldItems.Count; i++)
		{
			XamlElementViewModel xamlElementViewModel = _elementViews[e.OldStartingIndex];
			_elementViews.RemoveAt(e.OldStartingIndex);
			OnViewModelRemoved(xamlElementViewModel);
			NotifyCollectionChangedEventArgs e2 = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, xamlElementViewModel, e.OldStartingIndex);
			RaiseCollectionChanged(e2);
		}
	}

	private void Reset()
	{
		foreach (XamlElementViewModel elementView in _elementViews)
		{
			OnViewModelRemoved(elementView);
		}
		_elementViews.Clear();
		foreach (XamlElement item2 in Source)
		{
			XamlElementViewModel item = CreateViewModel(item2);
			_elementViews.Add(item);
		}
		RaiseCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
	}

	public IEnumerator<XamlElementViewModel> GetEnumerator()
	{
		return _elementViews.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public int IndexOf(XamlElementViewModel model)
	{
		return _elementViews.IndexOf(model);
	}

	public virtual void Insert(int index, object item)
	{
		if (Source == null)
		{
			throw new InvalidOperationException("Cannot insert while unattached");
		}
		using IActiveTransaction activeTransaction = Source.TransactionManager.BeginTransaction("add", TransactionPurpose.User);
		XamlElement item2 = BuildModelForItem(item);
		Source.Insert(index, item2);
		activeTransaction.Commit();
	}

	public virtual void ReplaceAt(int index, object item)
	{
		if (Source == null)
		{
			throw new InvalidOperationException("Cannot replace while unattached");
		}
		using IActiveTransaction activeTransaction = Source.TransactionManager.BeginTransaction("replace", TransactionPurpose.User);
		XamlElement value = BuildModelForItem(item);
		Source[index] = value;
		activeTransaction.Commit();
	}

	public bool Replace(XamlElementViewModel element, object item)
	{
		int num = _elementViews.IndexOf(element);
		if (num != -1)
		{
			ReplaceAt(num, item);
			return true;
		}
		return false;
	}

	public virtual void RemoveAt(int index)
	{
		if (Source == null)
		{
			throw new InvalidOperationException("Cannot remove while unattached");
		}
		using IActiveTransaction activeTransaction = Source.TransactionManager.BeginTransaction("remove", TransactionPurpose.User);
		Source.RemoveAt(index);
		activeTransaction.Commit();
	}

	public bool Remove(XamlElementViewModel model)
	{
		int num = _elementViews.IndexOf(model);
		if (num != -1)
		{
			RemoveAt(num);
			return true;
		}
		return false;
	}

	public void Add(object item)
	{
		if (Source == null)
		{
			throw new InvalidOperationException("Cannot add while unattached");
		}
		Insert(Source.Count, item);
	}

	public void Clear()
	{
		if (Source == null)
		{
			return;
		}
		using IActiveTransaction activeTransaction = Source.TransactionManager.BeginTransaction("clear", TransactionPurpose.User);
		Source.Clear();
		activeTransaction.Commit();
	}

	protected void RaiseCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		CollectionChanged?.Invoke(this, e);
	}

	protected abstract XamlElement BuildModelForItem(object item);

	protected abstract XamlElementViewModel CreateViewModel(XamlElement element);

	public virtual bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			OnSourceListCollectionChanged(sender, (NotifyCollectionChangedEventArgs)e);
			return true;
		}
		return false;
	}

	protected virtual void OnViewModelRemoved(XamlElementViewModel model)
	{
	}
}

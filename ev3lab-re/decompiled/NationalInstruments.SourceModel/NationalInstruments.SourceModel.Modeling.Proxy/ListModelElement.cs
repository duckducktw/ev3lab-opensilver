using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Design", "CA1010", Justification = "NeedstobethiswayforMEF")]
[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
[SuppressMessage("Microsoft.Design", "CA1039:ListsAreStronglyTyped", Justification = "ThisxamlElementclassisnotstronglytyped, andwealreadyimplementIList.WoulddoitifIcould, butyouwon'tletme.")]
public class ListModelElement : XamlElement, IList<XamlElement>, ITransactedCollection<XamlElement>, ICollection<XamlElement>, IEnumerable<XamlElement>, IEnumerable, INotifyCollectionChanged
{
	private List<XamlElement> _proxies = new List<XamlElement>();

	public XamlElement this[int index]
	{
		get
		{
			return _proxies[index];
		}
		set
		{
			XamlElement oldProxy = _proxies[index];
			ReplaceWithoutTransaction(index, value);
			TransactionRecruiter.EnlistListModelElementItem(this, ListChangeTypes.Replace, oldProxy, value, index, TransactionHints.None);
		}
	}

	public int Count => _proxies.Count;

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public bool IsFixedSize => false;

	public bool IsReadOnly => false;

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ListProxy", Justification = "TODO")]
	public IEnumerable<object> ObjectEnumerator
	{
		get
		{
			if (!IsPureModel)
			{
				return ((IList)ProxiedObjects.First()).Cast<object>();
			}
			throw new InvalidOperationException("Cannot get this property on a pure ListProxy.");
		}
	}

	public event NotifyCollectionChangedEventHandler CollectionChanged;

	internal override void DoAddProxiedObject(ProxiedElementEntry entry)
	{
		IList list = entry.ProxiedElement as IList;
		foreach (XamlElement proxy in _proxies)
		{
			ProxiedElementEntry proxiedEntryById = proxy.GetProxiedEntryById(entry.Id, createIfNotExists: true);
			list.Add(proxiedEntryById.EditingElement);
		}
		OnViewAdded(entry);
	}

	protected internal override void RemoveProxiedEntryById(int id)
	{
		foreach (XamlElement proxy in _proxies)
		{
			proxy.RemoveProxiedEntryById(id);
		}
		base.RemoveProxiedEntryById(id);
	}

	public int IndexOf(XamlElement item)
	{
		return _proxies.IndexOf(item);
	}

	public void Insert(int index, XamlElement item)
	{
		InsertWithoutTransaction(index, item);
		TransactionRecruiter.EnlistListModelElementItem(this, ListChangeTypes.Add, null, item, index, TransactionHints.None);
	}

	public void RemoveAt(int index)
	{
		XamlElement oldProxy = _proxies[index];
		RemoveWithoutTransaction(index);
		TransactionRecruiter.EnlistListModelElementItem(this, ListChangeTypes.Remove, oldProxy, null, index, TransactionHints.None);
	}

	internal void InsertWithoutTransaction(int index, XamlElement item)
	{
		_proxies.Insert(index, item);
		item.OwningXamlElement = this;
		foreach (ProxiedElementEntry proxiedEntry in ProxiedEntries)
		{
			ProxiedElementEntry proxiedEntryById = item.GetProxiedEntryById(proxiedEntry.Id, createIfNotExists: true);
			(proxiedEntry.ProxiedElement as IList).Insert(index, proxiedEntryById.EditingElement);
		}
	}

	internal void RemoveWithoutTransaction(int index)
	{
		_ = _proxies[index];
		_proxies.RemoveAt(index);
		foreach (object proxiedObject in ProxiedObjects)
		{
			(proxiedObject as IList).RemoveAt(index);
		}
	}

	internal void ReplaceWithoutTransaction(int index, XamlElement item)
	{
		_proxies[index] = item;
		_proxies[index].OwningXamlElement = this;
		foreach (ProxiedElementEntry proxiedEntry in ProxiedEntries)
		{
			ProxiedElementEntry proxiedEntryById = item.GetProxiedEntryById(proxiedEntry.Id, createIfNotExists: true);
			(proxiedEntry.ProxiedElement as IList)[index] = proxiedEntryById.EditingElement;
		}
	}

	public void Add(XamlElement item)
	{
		Insert(_proxies.Count, item);
	}

	public void Clear()
	{
		for (int num = _proxies.Count - 1; num >= 0; num--)
		{
			RemoveAt(num);
		}
	}

	public bool Contains(XamlElement item)
	{
		return _proxies.Contains(item);
	}

	public void CopyTo(XamlElement[] array, int arrayIndex)
	{
		_proxies.CopyTo(array, arrayIndex);
	}

	public bool Remove(XamlElement item)
	{
		int num = IndexOf(item);
		if (num != -1)
		{
			RemoveAt(num);
		}
		return num != -1;
	}

	public IEnumerator<XamlElement> GetEnumerator()
	{
		return _proxies.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "proxied", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ListProxy", Justification = "TODO")]
	public void AddObject(object item)
	{
		if (!IsPureModel)
		{
			XamlElement xamlElement = Host.GetExportedValue<XamlElementFactory>().CreateModelElement(item);
			Add(xamlElement);
			Dictionary<object, XamlElement> previousElements = new Dictionary<object, XamlElement>();
			xamlElement.RecursiveCreateModelElement(item, previousElements);
			return;
		}
		throw new InvalidOperationException("Cannot add a proxied element to a pure ListProxy.");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ListProxy", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "proxied", Justification = "TODO")]
	public void InsertObject(int index, object item)
	{
		if (!IsPureModel)
		{
			XamlElement xamlElement = Host.GetExportedValue<XamlElementFactory>().CreateModelElement(item);
			Insert(index, xamlElement);
			Dictionary<object, XamlElement> previousElements = new Dictionary<object, XamlElement>();
			xamlElement.RecursiveCreateModelElement(item, previousElements);
			return;
		}
		throw new InvalidOperationException("Cannot add a proxied element to a pure ListProxy.");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "proxied", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ListProxy", Justification = "TODO")]
	public void RemoveObject(object item)
	{
		if (!IsPureModel)
		{
			XamlElement xamlElement = _proxies.FirstOrDefault((XamlElement xamlElement2) => xamlElement2.ProxiedObjects.Contains(item));
			if (xamlElement != null)
			{
				Remove(xamlElement);
			}
			return;
		}
		throw new InvalidOperationException("Cannot remove a proxied element from a pure ListProxy.");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ListProxy", Justification = "TODO")]
	public bool ContainsObject(object item)
	{
		if (!IsPureModel)
		{
			return _proxies.Any((XamlElement xamlElement) => xamlElement.ProxiedObjects.Contains(item));
		}
		throw new InvalidOperationException("Cannot call this method on a pure ListProxy.");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "ListProxy", Justification = "TODO")]
	public int IndexOfObject(object item)
	{
		if (!IsPureModel)
		{
			XamlElement xamlElement = _proxies.FirstOrDefault((XamlElement xamlElement2) => xamlElement2.ProxiedObjects.Contains(item));
			if (xamlElement == null)
			{
				return -1;
			}
			return IndexOf(xamlElement);
		}
		throw new InvalidOperationException("Cannot call this method on a pure ListProxy.");
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	public void UpdateFromProxiedList(Func<object, XamlElement> xamlElementCreator)
	{
		IList list = ProxiedEntries.First().ProxiedElement as IList;
		for (int i = _proxies.Count; i < list.Count; i++)
		{
			object arg = list[i];
			XamlElement xamlElement = xamlElementCreator(arg);
			_proxies.Add(xamlElement);
			xamlElement.OwningXamlElement = this;
			TransactionRecruiter.EnlistListModelElementItem(this, ListChangeTypes.Add, null, xamlElement, i, TransactionHints.None);
		}
	}

	protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		CollectionChanged?.Invoke(this, e);
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Argument will be cast NotifyCollectionChangedEventArgs eventually.")]
	public void EnqueueCollectionChanged(TransactedEventManager eventManager, TransactionItem item, NotifyCollectionChangedEventArgs e)
	{
		eventManager.EnqueueEvent(item, e, (EventArgs args) =>
		{
			OnCollectionChanged((NotifyCollectionChangedEventArgs)args);
		});
	}

	public override IEnumerable<XamlElement> GetXamlElementDescendants()
	{
		return base.GetXamlElementDescendants().Concat(_proxies);
	}
}

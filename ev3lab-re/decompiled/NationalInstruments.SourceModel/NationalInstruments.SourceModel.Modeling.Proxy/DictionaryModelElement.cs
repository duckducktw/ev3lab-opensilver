using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Design", "CA1035:ICollectionImplementationsHaveStronglyTypedMembers", Justification = "Haven'tdoneityet.")]
[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public class DictionaryModelElement : XamlElement, IDictionary<object, XamlElement>, ICollection<KeyValuePair<object, XamlElement>>, IEnumerable<KeyValuePair<object, XamlElement>>, IEnumerable
{
	private Dictionary<object, XamlElement> _keyedProxies = new Dictionary<object, XamlElement>();

	protected Dictionary<object, XamlElement> KeyedProxies => _keyedProxies;

	public ICollection<object> Keys => _keyedProxies.Keys;

	public ICollection<XamlElement> Values => _keyedProxies.Values;

	public XamlElement this[object key]
	{
		get
		{
			return _keyedProxies[key];
		}
		set
		{
			if (TryGetValue(key, out var value2))
			{
				ReplaceWithoutTransaction(key, value);
				TransactionRecruiter.EnlistDictionaryModelElementItem(this, DictionaryChangeTypes.Replace, value2, value, key, TransactionHints.None);
			}
			else
			{
				AddWithoutTransaction(key, value);
				TransactionRecruiter.EnlistDictionaryModelElementItem(this, DictionaryChangeTypes.Add, null, value, key, TransactionHints.None);
			}
		}
	}

	public int Count => _keyedProxies.Count;

	public bool IsReadOnly => false;

	protected internal override void OnViewRemoved(ProxiedElementEntry entry)
	{
		base.OnViewRemoved(entry);
		IDictionary dictionary = entry.ProxiedElement as IDictionary;
		if (!dictionary.IsReadOnly)
		{
			dictionary.Clear();
		}
	}

	internal override void DoAddProxiedObject(ProxiedElementEntry entry)
	{
		base.DoAddProxiedObject(entry);
		foreach (KeyValuePair<object, XamlElement> keyedProxy in _keyedProxies)
		{
			ProxiedElementEntry proxiedEntryById = keyedProxy.Value.GetProxiedEntryById(entry.Id, createIfNotExists: true);
			(entry.ProxiedElement as IDictionary).Add(keyedProxy.Key, proxiedEntryById.EditingElement);
		}
	}

	protected internal override void RemoveProxiedEntryById(int id)
	{
		foreach (XamlElement value in _keyedProxies.Values)
		{
			value.RemoveProxiedEntryById(id);
		}
		base.RemoveProxiedEntryById(id);
	}

	internal void AddWithoutTransaction(object key, XamlElement value)
	{
		_keyedProxies[key] = value;
		IEnumerator<object> enumerator = value.ProxiedObjects.GetEnumerator();
		foreach (object proxiedObject in ProxiedObjects)
		{
			enumerator.MoveNext();
			(proxiedObject as IDictionary).Add(key, enumerator.Current);
		}
	}

	internal bool RemoveWithoutTransaction(object key)
	{
		bool result = _keyedProxies.Remove(key);
		foreach (object proxiedObject in ProxiedObjects)
		{
			(proxiedObject as IDictionary).Remove(key);
		}
		return result;
	}

	internal void ReplaceWithoutTransaction(object key, XamlElement newValue)
	{
		_keyedProxies[key] = newValue;
		IEnumerator<object> enumerator = newValue.ProxiedObjects.GetEnumerator();
		foreach (object proxiedObject in ProxiedObjects)
		{
			enumerator.MoveNext();
			(proxiedObject as IDictionary)[key] = enumerator.Current;
		}
	}

	public void Add(object key, XamlElement value)
	{
		AddWithoutTransaction(key, value);
		TransactionRecruiter.EnlistDictionaryModelElementItem(this, DictionaryChangeTypes.Add, null, value, key, TransactionHints.None);
	}

	public bool ContainsKey(object key)
	{
		return _keyedProxies.ContainsKey(key);
	}

	public bool Remove(object key)
	{
		bool flag = TryGetValue(key, out var value);
		if (flag)
		{
			RemoveWithoutTransaction(key);
			TransactionRecruiter.EnlistDictionaryModelElementItem(this, DictionaryChangeTypes.Clear, value, null, key, TransactionHints.None);
		}
		return flag;
	}

	public bool TryGetValue(object key, out XamlElement value)
	{
		return _keyedProxies.TryGetValue(key, out value);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "DictionaryProxy", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "proxied", Justification = "TODO")]
	public void AddObject(object key, object value)
	{
		if (!IsPureModel)
		{
			XamlElement value2 = Host.GetExportedValue<XamlElementFactory>().CreateModelElement(value);
			Add(key, value2);
			return;
		}
		throw new InvalidOperationException("Cannot add a new proxied element to a pure DictionaryProxy.");
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "Have to use an out parameter here to mimic TryGetValue.")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "DictionaryProxy", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1007:UseGenericsWhereAppropriate", Justification = "Usingagenerichereisnotpossible.")]
	public void TryGetObjectValue(object key, out object value)
	{
		value = null;
		if (!IsPureModel)
		{
			value = (ProxiedObjects.First() as IDictionary)[key];
			return;
		}
		throw new InvalidOperationException("Cannot call this method on a pure DictionaryProxy.");
	}

	public void Add(KeyValuePair<object, XamlElement> item)
	{
		Add(item.Key, item.Value);
	}

	public void Clear()
	{
		_keyedProxies.Clear();
	}

	public bool Contains(KeyValuePair<object, XamlElement> item)
	{
		if (ContainsKey(item.Key))
		{
			return this[item.Key] == item.Value;
		}
		return false;
	}

	public void CopyTo(KeyValuePair<object, XamlElement>[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(KeyValuePair<object, XamlElement> item)
	{
		if (this[item.Key] == item.Value)
		{
			return Remove(item.Key);
		}
		return false;
	}

	public IEnumerator<KeyValuePair<object, XamlElement>> GetEnumerator()
	{
		return new DictionaryProxyEnumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public override IEnumerable<XamlElement> GetXamlElementDescendants()
	{
		return base.GetXamlElementDescendants().Concat(Values);
	}
}

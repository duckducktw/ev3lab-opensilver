using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Security;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public class ExtendedPropertyDictionary : IDictionary, ICollection, IEnumerable, ISerializable, ICloneable
{
	private const string ExtendedPropertiesKey = "ExtendedProperties";

	private NationalInstruments.Internal.Hashtable _extendedProperties;

	public int Count => _extendedProperties.Count;

	public object this[string key]
	{
		get
		{
			if (key == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("key");
			}
			return _extendedProperties[key];
		}
		set
		{
			if (key == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("key");
			}
			_extendedProperties[key] = value;
			OnValueChanged(new ExtendedPropertyChangedEventArgs(key));
		}
	}

	object IDictionary.this[object key]
	{
		get
		{
			if (!(key is string))
			{
				throw GetInvalidTypeException(key);
			}
			return this[key as string];
		}
		set
		{
			if (!(key is string))
			{
				throw GetInvalidTypeException(key);
			}
			this[key as string] = value;
		}
	}

	public ICollection Keys => _extendedProperties.Keys;

	public ICollection Values => _extendedProperties.Values;

	bool ICollection.IsSynchronized => _extendedProperties.IsSynchronized;

	object ICollection.SyncRoot => _extendedProperties.SyncRoot;

	bool IDictionary.IsFixedSize => _extendedProperties.IsFixedSize;

	bool IDictionary.IsReadOnly => _extendedProperties.IsReadOnly;

	internal event ExtendedPropertyChangedEventHandler ValueChanged;

	public ExtendedPropertyDictionary()
	{
		_extendedProperties = new NationalInstruments.Internal.Hashtable();
	}

	protected ExtendedPropertyDictionary(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_extendedProperties = (NationalInstruments.Internal.Hashtable)info.GetValue("ExtendedProperties", typeof(NationalInstruments.Internal.Hashtable));
	}

	[SecurityCritical]
	protected virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
	}

	[SecurityCritical]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		GetObjectData(info, context);
	}

	public void Clear()
	{
		string[] array = new string[_extendedProperties.Keys.Count];
		_extendedProperties.Keys.CopyTo(array, 0);
		_extendedProperties.Clear();
		string[] array2 = array;
		foreach (string key in array2)
		{
			OnValueChanged(new ExtendedPropertyChangedEventArgs(key));
		}
	}

	public IDictionaryEnumerator GetEnumerator()
	{
		return _extendedProperties.GetEnumerator();
	}

	public void Add(string key, object value)
	{
		if (key == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("key");
		}
		_extendedProperties.Add(key, value);
		OnValueChanged(new ExtendedPropertyChangedEventArgs(key));
	}

	void IDictionary.Add(object key, object value)
	{
		if (!(key is string))
		{
			throw GetInvalidTypeException(key);
		}
		Add(key as string, value);
	}

	public bool Contains(string key)
	{
		if (key == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("key");
		}
		return _extendedProperties.ContainsKey(key);
	}

	bool IDictionary.Contains(object key)
	{
		if (!(key is string))
		{
			throw GetInvalidTypeException(key);
		}
		return Contains(key as string);
	}

	public void Remove(string key)
	{
		if (key == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("key");
		}
		_extendedProperties.Remove(key);
		OnValueChanged(new ExtendedPropertyChangedEventArgs(key));
	}

	void IDictionary.Remove(object key)
	{
		if (!(key is string))
		{
			throw GetInvalidTypeException(key);
		}
		Remove(key as string);
	}

	public ExtendedPropertyDictionary Clone()
	{
		ExtendedPropertyDictionary extendedPropertyDictionary = new ExtendedPropertyDictionary();
		extendedPropertyDictionary._extendedProperties = _extendedProperties.Clone() as NationalInstruments.Internal.Hashtable;
		return extendedPropertyDictionary;
	}

	internal virtual void OnValueChanged(ExtendedPropertyChangedEventArgs e)
	{
		if (ValueChanged != null)
		{
			ValueChanged(this, e);
		}
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	void ICollection.CopyTo(Array array, int index)
	{
		_extendedProperties.CopyTo(array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		IEnumerable extendedProperties = _extendedProperties;
		return extendedProperties.GetEnumerator();
	}

	private Exception GetInvalidTypeException(object obj)
	{
		return ExceptionBuilderBase.TypedCollectionDoesNotSupportType(typeof(string), obj);
	}
}

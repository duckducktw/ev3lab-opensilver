using System;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Xml.Serialization;

namespace NationalInstruments.Core.Platform.Restricted;

public sealed class DataObject : IDataObject
{
	private SerializableDictionary<string, object> _dictionary;

	public DataObject(Type format, object data)
		: this("PersistentObject", data)
	{
	}

	public DataObject(string format, object data)
		: this(format, data, autoConvert: true)
	{
	}

	public DataObject(string format, object data, bool autoConvert)
	{
		if (format.Equals("PersistentObject", StringComparison.OrdinalIgnoreCase))
		{
			_ = data is IXmlSerializable;
		}
		_dictionary = new SerializableDictionary<string, object>();
		_dictionary.Add(format, data);
	}

	object IDataObject.GetData(string dataType)
	{
		object value = null;
		if (_dictionary.TryGetValue(dataType, out value))
		{
			return value;
		}
		return null;
	}

	object IDataObject.GetData(Type dataType)
	{
		object value = null;
		if (_dictionary.TryGetValue("PersistentObject", out value) && value.GetType().IsAssignableFrom(dataType))
		{
			return value;
		}
		return null;
	}

	object IDataObject.GetData(string dataType, bool convert)
	{
		object value = null;
		if (_dictionary.TryGetValue(dataType, out value))
		{
			return value;
		}
		return null;
	}

	bool IDataObject.GetDataPresent(string dataType)
	{
		return _dictionary.ContainsKey(dataType);
	}

	bool IDataObject.GetDataPresent(Type dataType)
	{
		object value = null;
		if (_dictionary.TryGetValue("PersistentObject", out value) && value.GetType().IsAssignableFrom(dataType))
		{
			return true;
		}
		return false;
	}

	bool IDataObject.GetDataPresent(string dataType, bool convert)
	{
		return _dictionary.ContainsKey(dataType);
	}

	string[] IDataObject.GetFormats()
	{
		return _dictionary.Keys.ToArray();
	}

	string[] IDataObject.GetFormats(bool autoConvert)
	{
		return _dictionary.Keys.ToArray();
	}

	void IDataObject.SetData(object data)
	{
		((IDataObject)this).SetData(data.GetType(), data);
	}

	void IDataObject.SetData(string dataType, object data)
	{
		((IDataObject)this).SetData(dataType, data, true);
	}

	void IDataObject.SetData(Type dataType, object data)
	{
		((IDataObject)this).SetData(dataType.Name, data);
	}

	void IDataObject.SetData(string dataType, object data, bool convert)
	{
		if (string.IsNullOrEmpty(dataType))
		{
			throw new ArgumentNullException("dataType");
		}
		_dictionary[dataType] = data;
	}
}

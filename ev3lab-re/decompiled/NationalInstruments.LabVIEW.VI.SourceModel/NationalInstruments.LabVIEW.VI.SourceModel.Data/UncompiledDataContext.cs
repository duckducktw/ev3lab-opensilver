using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Data;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Uncompiled", Justification = "TODO")]
public class UncompiledDataContext : IEditDataContext
{
	private List<string> _names;

	private List<BuiltinDataType> _types;

	private List<object> _values;

	public IEnumerable<string> PropertyNames => _names;

	public UncompiledDataContext()
		: this(new string[0], new BuiltinDataType[0], new object[0])
	{
	}

	public UncompiledDataContext(IEnumerable<string> names, IEnumerable<BuiltinDataType> types)
	{
		if (names.Count() != types.Count())
		{
			throw new ArgumentException("enumeration counts do not match");
		}
		_names = names.ToList();
		_types = types.ToList();
		_values = new List<object>();
		foreach (BuiltinDataType type in types)
		{
			_values.Add(GetDefaultForType(type));
		}
	}

	public UncompiledDataContext(IEnumerable<string> names, IEnumerable<BuiltinDataType> types, IEnumerable<object> values)
	{
		if (names.Count() != types.Count() || names.Count() != values.Count())
		{
			throw new ArgumentException("enumeration counts do not match");
		}
		_names = names.ToList();
		_types = types.ToList();
		_values = values.ToList();
	}

	public void AddProperty(string name, BuiltinDataType type)
	{
		AddProperty(name, type, GetDefaultForType(type));
	}

	public void AddProperty(string name, BuiltinDataType type, object value)
	{
		int num = ListHelper.FindIndex(_names, (string n) => n == name);
		if (num >= 0)
		{
			throw new ArgumentException("a property with that name already exists");
		}
		_names.Add(name);
		_types.Add(type);
		_values.Add(value);
	}

	public void RemoveProperty(string name)
	{
		int num = ListHelper.FindIndex(_names, (string n) => n == name);
		if (num < 0)
		{
			throw new ArgumentException("no property with that name exists");
		}
		_names.RemoveAt(num);
		_types.RemoveAt(num);
		_values.RemoveAt(num);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private object GetDefaultForType(BuiltinDataType type)
	{
		return type.CreateDefaultValue();
	}

	public IDataType GetPropertyType(string propertyName)
	{
		int num = ListHelper.FindIndex(_names, (string name) => name == propertyName);
		if (num >= 0)
		{
			return _types[num];
		}
		return null;
	}

	public object GetPropertyValue(string propertyName)
	{
		int num = ListHelper.FindIndex(_names, (string name) => name == propertyName);
		if (num >= 0)
		{
			return _values[num];
		}
		return null;
	}

	public void SetPropertyValue(string propertyName, object value)
	{
		int num = ListHelper.FindIndex(_names, (string name) => name == propertyName);
		if (num >= 0)
		{
			_values[num] = value;
		}
	}
}

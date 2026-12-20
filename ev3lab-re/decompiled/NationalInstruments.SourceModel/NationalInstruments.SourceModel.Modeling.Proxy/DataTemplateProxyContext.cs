using System;
using System.ComponentModel;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[TypeConverter(typeof(DataTemplateContextConverter))]
public class DataTemplateProxyContext : IEquatable<DataTemplateProxyContext>
{
	private Guid _value;

	public DataTemplateProxyContext()
	{
		_value = Guid.NewGuid();
	}

	public DataTemplateProxyContext(Guid value)
	{
		_value = value;
	}

	public bool Equals(DataTemplateProxyContext other)
	{
		if (other == null)
		{
			return false;
		}
		return _value == other._value;
	}

	public override bool Equals(object obj)
	{
		if (obj is DataTemplateProxyContext other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _value.GetHashCode();
	}

	public override string ToString()
	{
		_value.ToByteArray();
		return _value.ToString();
	}
}

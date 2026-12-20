using System.ComponentModel;
using System.Diagnostics;

namespace System.Runtime.Serialization;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class SerializationInfo
{
	[Conditional("NEVER")]
	public void AddValue(string key, object value)
	{
		throw new NotSupportedException();
	}

	[Conditional("NEVER")]
	public void AddValue(string key, object value, Type type)
	{
		throw new NotSupportedException();
	}

	public bool GetBoolean(string key)
	{
		throw new NotSupportedException();
	}

	public DateTime GetDateTime(string key)
	{
		throw new NotSupportedException();
	}

	public double GetDouble(string key)
	{
		throw new NotSupportedException();
	}

	public short GetInt16(string key)
	{
		throw new NotSupportedException();
	}

	public int GetInt32(string key)
	{
		throw new NotSupportedException();
	}

	public string GetString(string key)
	{
		throw new NotSupportedException();
	}

	public object GetValue(string key, Type type)
	{
		throw new NotSupportedException();
	}
}

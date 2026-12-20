using System;
using System.Collections.Generic;

namespace Microsoft.Silverlight.Testing.Harness;

public class TestClassInstanceDictionary : Dictionary<Type, object>
{
	public object GetInstance(Type type)
	{
		if (!ContainsKey(type) || base[type] == null)
		{
			object value = Activator.CreateInstance(type);
			base[type] = value;
		}
		return base[type];
	}

	public void ClearInstance(Type type)
	{
		if (ContainsKey(type))
		{
			Remove(type);
		}
	}
}

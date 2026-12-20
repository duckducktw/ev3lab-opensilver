using System.Collections.Generic;

namespace Microsoft.Silverlight.Testing.Harness;

public class DecoratorDictionary : Dictionary<object, object>
{
	public bool HasDecorator(object decoratorKey)
	{
		return ContainsKey(decoratorKey);
	}

	public bool HasDecorators(params object[] decorators)
	{
		if (decorators != null)
		{
			foreach (object key in decorators)
			{
				if (!ContainsKey(key))
				{
					return false;
				}
			}
		}
		return true;
	}

	public object GetDecorator(object decoratorKey)
	{
		object value = null;
		TryGetValue(decoratorKey, out value);
		return value;
	}
}

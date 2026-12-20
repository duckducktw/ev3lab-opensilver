using System;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.Internal;

internal sealed class DefaultValueProvider : IValueProvider
{
	public static readonly IValueProvider Default = new DefaultValueProvider(null);

	private readonly object _defaultValue;

	public DefaultValueProvider(Type elementType)
	{
		if ((object)elementType != null && (object)elementType != typeof(void) && elementType.IsValueType)
		{
			_defaultValue = Activator.CreateInstance(elementType);
		}
		else if ((object)elementType == typeof(string))
		{
			_defaultValue = string.Empty;
		}
		else
		{
			_defaultValue = null;
		}
	}

	public object GetValueInstance()
	{
		return _defaultValue;
	}
}

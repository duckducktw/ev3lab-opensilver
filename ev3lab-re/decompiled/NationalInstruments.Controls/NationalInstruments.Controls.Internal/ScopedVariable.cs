using System;
using System.Collections.Generic;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal class ScopedVariable<T>
{
	private sealed class ResetValue : IDisposable
	{
		private ScopedVariable<T> _variable;

		public ResetValue(ScopedVariable<T> variable)
		{
			_variable = variable;
		}

		public void Dispose()
		{
			if (_variable != null)
			{
				_variable._value = _variable.DefaultValue;
				_variable = null;
			}
		}
	}

	private readonly string _name;

	private readonly T _defaultValue;

	private T _value;

	public string Name => _name;

	public T DefaultValue => _defaultValue;

	public T Value => _value;

	public bool IsSet => !EqualityComparer<T>.Default.Equals(Value, DefaultValue);

	public ScopedVariable(string name, T defaultValue)
	{
		_name = name;
		_defaultValue = defaultValue;
		_value = defaultValue;
	}

	public IDisposable SetValue(T newValue)
	{
		_value = newValue;
		return new ResetValue(this);
	}

	public override string ToString()
	{
		return "{0} {1}: Value={2}, IsSet={3}".FormatWithCurrentCulture(GetType().GetDisplayName(), Name, Value, IsSet);
	}
}

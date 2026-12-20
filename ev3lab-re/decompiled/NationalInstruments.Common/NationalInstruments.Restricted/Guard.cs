using System;
using System.ComponentModel;
using System.Globalization;
using NationalInstruments.Internal;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public struct Guard<T>(bool isParam, T value, string name)
{
	public readonly bool IsParam = isParam;

	public readonly T Value = value;

	public readonly string Name = name;

	public Guard<T> Satisfies(bool condition, Func<object, string, string, Exception> exceptionCreator, string format, params object[] args)
	{
		if (!condition)
		{
			string arg = string.Format(CultureInfo.InvariantCulture, format, args);
			Exception ex = exceptionCreator(Value, Name, arg);
			Log.Error(ex);
			throw ex;
		}
		return this;
	}

	public Guard<T> Satisfies(bool condition, string format, params object[] args)
	{
		Func<object, string, string, Exception> defaultExceptionCreator = GetDefaultExceptionCreator(IsParam);
		return Satisfies(condition, defaultExceptionCreator, format, args);
	}

	public Guard<U> Is<U>()
	{
		Satisfies(Value is U, "Expected {0} instance to derive from {1}.", typeof(T), typeof(U));
		return new Guard<U>(IsParam, (U)(object)Value, Name);
	}

	private static Func<object, string, string, Exception> GetDefaultExceptionCreator(bool isParam)
	{
		if (!isParam)
		{
			return GuardExceptions.DefaultValueExceptionCreator;
		}
		return GuardExceptions.DefaultParamExceptionCreator;
	}
}

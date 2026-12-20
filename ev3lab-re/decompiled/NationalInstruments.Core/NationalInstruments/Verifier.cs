using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NationalInstruments;

public static class Verifier
{
	public static void VerifyNothing<T>(this T value)
	{
	}

	public static void VerifyDebugOnly<T>(this T value, Func<T, bool> checker, Action<string> generateException, string valueName)
	{
	}

	public static void VerifyDebugOnly<T>(this T value, Func<T, bool> checker, Action<string, string> generateException, string valueName, string message)
	{
	}

	public static void VerifyDebugOnly<T>(this T value, bool check, Action<string> generateException, string valueName)
	{
	}

	public static void VerifyDebugOnly<T>(this T value, bool check, Action<string, string> generateException, string valueName, string message)
	{
	}

	public static void VerifyDebugOnly(Func<bool> checker, Action generateException)
	{
	}

	public static void VerifyDebugOnly(bool check, Action generateException)
	{
	}

	public static void VerifyDebugOnly(bool check, Action<string> generateException, string message)
	{
	}

	public static void VerifyDebugOnly(Func<bool> checker, Action<string> generateException, string message)
	{
	}

	public static void Verify<T>(this T value, Func<T, bool> checker, Action<string> generateException, string valueName)
	{
		checker.VerifyArgumentIsNotNull("checker");
		generateException.VerifyArgumentIsNotNull("generateException");
		if (!checker(value))
		{
			generateException(valueName);
		}
	}

	public static void Verify<T>(this T value, Func<T, bool> checker, Action<string, string> generateException, string valueName, string message)
	{
		checker.VerifyArgumentIsNotNull("checker");
		generateException.VerifyArgumentIsNotNull("generateException");
		if (!checker(value))
		{
			generateException(valueName, message);
		}
	}

	public static void Verify<T>(this T value, bool check, Action<string> generateException, string valueName)
	{
		generateException.VerifyArgumentIsNotNull("generateException");
		if (!check)
		{
			generateException(valueName);
		}
	}

	public static void Verify<T>(this T value, bool check, Action<string, string> generateException, string valueName, string message)
	{
		generateException.VerifyArgumentIsNotNull("generateException");
		if (!check)
		{
			generateException(valueName, message);
		}
	}

	public static void Verify(Func<bool> checker, Action generateException)
	{
		checker.VerifyArgumentIsNotNull("checker");
		generateException.VerifyArgumentIsNotNull("generateException");
		if (!checker())
		{
			generateException();
		}
	}

	public static void Verify(bool check, Action generateException)
	{
		generateException.VerifyArgumentIsNotNull("generateException");
		if (!check)
		{
			generateException();
		}
	}

	public static void Verify(Func<bool> checker, Action<string> generateException, string message)
	{
		checker.VerifyArgumentIsNotNull("checker");
		generateException.VerifyArgumentIsNotNull("generateException");
		if (!checker())
		{
			generateException(message);
		}
	}

	public static void Verify(bool check, Action<string> generateException, string message)
	{
		generateException.VerifyArgumentIsNotNull("generateException");
		if (!check)
		{
			generateException(message);
		}
	}

	public static void VerifyArgumentIsNotNull<T>(this T value, string valueName) where T : class
	{
		if (value == null)
		{
			throw new ArgumentNullException(valueName);
		}
	}

	public static void VerifyValueIsNotNull<T>(this T value, string valueName) where T : class
	{
		if (value == null)
		{
			throw new InvalidOperationException(valueName);
		}
	}

	public static void VerifyArgumentIsNotNullOrEmpty(this string value, string valueName)
	{
		if (value == null)
		{
			throw new ArgumentNullException(valueName);
		}
		if (value.Length == 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The value {0} should not be Null or Empty", new object[1] { valueName }));
		}
	}

	public static void VerifyValueIsNotNullOrEmpty(this string value, string valueName)
	{
		if (value == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The value {0} should not be Null", new object[1] { valueName }));
		}
		if (value.Length == 0)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The value {0} should not be Empty", new object[1] { valueName }));
		}
	}

	public static void VerifyArgumentIsNotNullOrContainsNull<T>(this IEnumerable<T> value, string argumentName) where T : class
	{
		value.VerifyArgumentIsNotNull(argumentName);
		if (value.Any((T element) => element == null))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Elements in {0} should not be null", new object[1] { argumentName }));
		}
	}

	public static void VerifyValueIsNotNullOrContainsNull<T>(this IEnumerable<T> value, string valueName) where T : class
	{
		value.VerifyArgumentIsNotNull(valueName);
		if (value.Any((T element) => element == null))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Elements in {0} should not be null", new object[1] { valueName }));
		}
	}

	public static void VerifyArgumentNotReferenceEqualsTo(this object value, object other, string argumentName)
	{
		if (object.ReferenceEquals(value, other))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "{0} was an invalid value", new object[1] { argumentName }));
		}
	}

	public static void VerifyValueNotReferenceEqualsTo(this object value, object other, string valueName)
	{
		if (object.ReferenceEquals(value, other))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0} was an invalid value", new object[1] { valueName }));
		}
	}

	public static void VerifyArgumentIsValidEnumValue(this Enum enumValue, string valueName)
	{
		Type type = enumValue.GetType();
		if (!Enum.IsDefined(type, enumValue) && type.GetCustomAttributes(typeof(FlagsAttribute), inherit: false).Length <= 0)
		{
			throw new ArgumentOutOfRangeException(valueName);
		}
	}

	public static void VerifyValueIsValidEnumValue(this Enum enumValue, string valueName)
	{
		Type type = enumValue.GetType();
		if (!Enum.IsDefined(type, enumValue) && type.GetCustomAttributes(typeof(FlagsAttribute), inherit: false).Length <= 0)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The value [{0}] falls outside the range of the enumeration [{1}]", new object[2] { valueName, type.FullName }));
		}
	}

	public static void VerifyArgumentIsOfType<T>(this object value, string valueName)
	{
		if (!(value is T))
		{
			throw new ArgumentException(valueName);
		}
	}

	public static void VerifyValueIsOfType<T>(this object value, string valueName)
	{
		if (!(value is T))
		{
			throw new InvalidOperationException(valueName);
		}
	}
}

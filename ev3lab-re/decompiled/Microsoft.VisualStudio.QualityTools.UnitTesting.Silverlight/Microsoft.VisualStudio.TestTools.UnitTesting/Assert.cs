using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting.Resources;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

public static class Assert
{
	public static string error = string.Empty;

	public static void IsTrue(bool condition)
	{
		IsTrue(condition, string.Empty, null);
	}

	public static void IsTrue(bool condition, string message)
	{
		IsTrue(condition, message, null);
	}

	public static void IsTrue(bool condition, string message, params object[] parameters)
	{
		if (!condition)
		{
			HandleFail("Assert.IsTrue", message, parameters);
		}
	}

	public static void IsFalse(bool condition)
	{
		IsFalse(condition, string.Empty, null);
	}

	public static void IsFalse(bool condition, string message)
	{
		IsFalse(condition, message, null);
	}

	public static void IsFalse(bool condition, string message, params object[] parameters)
	{
		if (condition)
		{
			HandleFail("Assert.IsFalse", message, parameters);
		}
	}

	public static void IsNull(object value)
	{
		IsNull(value, string.Empty, null);
	}

	public static void IsNull(object value, string message)
	{
		IsNull(value, message, null);
	}

	public static void IsNull(object value, string message, params object[] parameters)
	{
		if (value != null)
		{
			HandleFail("Assert.IsNull", message, parameters);
		}
	}

	public static void IsNotNull(object value)
	{
		IsNotNull(value, string.Empty, null);
	}

	public static void IsNotNull(object value, string message)
	{
		IsNotNull(value, message, null);
	}

	public static void IsNotNull(object value, string message, params object[] parameters)
	{
		if (value == null)
		{
			HandleFail("Assert.IsNotNull", message, parameters);
		}
	}

	public static void AreSame(object expected, object actual)
	{
		AreSame(expected, actual, string.Empty, null);
	}

	public static void AreSame(object expected, object actual, string message)
	{
		AreSame(expected, actual, message, null);
	}

	public static void AreSame(object expected, object actual, string message, params object[] parameters)
	{
		if (!object.ReferenceEquals(expected, actual))
		{
			string message2 = message;
			if (expected is ValueType && actual is ValueType)
			{
				message2 = FrameworkMessages.AreSameGivenValues((message == null) ? string.Empty : ReplaceNulls(message));
			}
			HandleFail("Assert.AreSame", message2, parameters);
		}
	}

	public static void AreNotSame(object notExpected, object actual)
	{
		AreNotSame(notExpected, actual, string.Empty, null);
	}

	public static void AreNotSame(object notExpected, object actual, string message)
	{
		AreNotSame(notExpected, actual, message, null);
	}

	public static void AreNotSame(object notExpected, object actual, string message, params object[] parameters)
	{
		if (object.ReferenceEquals(notExpected, actual))
		{
			HandleFail("Assert.AreNotSame", message, parameters);
		}
	}

	public static void AreEqual<T>(T expected, T actual)
	{
		AreEqual(expected, actual, string.Empty, null);
	}

	public static void AreEqual<T>(T expected, T actual, string message)
	{
		AreEqual(expected, actual, message, null);
	}

	public static void AreEqual<T>(T expected, T actual, string message, params object[] parameters)
	{
		if (!object.Equals(expected, actual))
		{
			string message2 = ((actual == null || expected == null || actual.GetType().Equals(expected.GetType())) ? FrameworkMessages.AreEqualFailMsg((message == null) ? string.Empty : ReplaceNulls(message), ReplaceNulls(expected), ReplaceNulls(actual)) : FrameworkMessages.AreEqualDifferentTypesFailMsg((message == null) ? string.Empty : ReplaceNulls(message), ReplaceNulls(expected), expected.GetType().FullName, ReplaceNulls(actual), actual.GetType().FullName));
			HandleFail("Assert.AreEqual", message2, parameters);
		}
	}

	public static void AreNotEqual<T>(T notExpected, T actual)
	{
		AreNotEqual(notExpected, actual, string.Empty, null);
	}

	public static void AreNotEqual<T>(T notExpected, T actual, string message)
	{
		AreNotEqual(notExpected, actual, message, null);
	}

	public static void AreNotEqual<T>(T notExpected, T actual, string message, params object[] parameters)
	{
		if (object.Equals(notExpected, actual))
		{
			string message2 = FrameworkMessages.AreNotEqualFailMsg((message == null) ? string.Empty : ReplaceNulls(message), ReplaceNulls(notExpected), ReplaceNulls(actual));
			HandleFail("Assert.AreNotEqual", message2, parameters);
		}
	}

	public static void AreEqual(object expected, object actual)
	{
		AreEqual(expected, actual, string.Empty, null);
	}

	public static void AreEqual(object expected, object actual, string message)
	{
		AreEqual(expected, actual, message, null);
	}

	public static void AreEqual(object expected, object actual, string message, params object[] parameters)
	{
		Assert.AreEqual<object>(expected, actual, message, parameters);
	}

	public static void AreNotEqual(object notExpected, object actual)
	{
		AreNotEqual(notExpected, actual, string.Empty, null);
	}

	public static void AreNotEqual(object notExpected, object actual, string message)
	{
		AreNotEqual(notExpected, actual, message, null);
	}

	public static void AreNotEqual(object notExpected, object actual, string message, params object[] parameters)
	{
		Assert.AreNotEqual<object>(notExpected, actual, message, parameters);
	}

	public static void AreEqual(float expected, float actual, float delta)
	{
		AreEqual(expected, actual, delta, string.Empty, null);
	}

	public static void AreEqual(float expected, float actual, float delta, string message)
	{
		AreEqual(expected, actual, delta, message, null);
	}

	public static void AreEqual(float expected, float actual, float delta, string message, params object[] parameters)
	{
		if (Math.Abs(expected - actual) > delta)
		{
			string message2 = FrameworkMessages.AreEqualDeltaFailMsg((message == null) ? string.Empty : ReplaceNulls(message), expected.ToString(CultureInfo.CurrentCulture.NumberFormat), actual.ToString(CultureInfo.CurrentCulture.NumberFormat), delta.ToString(CultureInfo.CurrentCulture.NumberFormat));
			HandleFail("Assert.AreEqual", message2, parameters);
		}
	}

	public static void AreNotEqual(float notExpected, float actual, float delta)
	{
		AreNotEqual(notExpected, actual, delta, string.Empty, null);
	}

	public static void AreNotEqual(float notExpected, float actual, float delta, string message)
	{
		AreNotEqual(notExpected, actual, delta, message, null);
	}

	public static void AreNotEqual(float notExpected, float actual, float delta, string message, params object[] parameters)
	{
		if (Math.Abs(notExpected - actual) <= delta)
		{
			string message2 = FrameworkMessages.AreNotEqualDeltaFailMsg((message == null) ? string.Empty : ReplaceNulls(message), notExpected.ToString(CultureInfo.CurrentCulture.NumberFormat), actual.ToString(CultureInfo.CurrentCulture.NumberFormat), delta.ToString(CultureInfo.CurrentCulture.NumberFormat));
			HandleFail("Assert.AreNotEqual", message2, parameters);
		}
	}

	public static void AreEqual(double expected, double actual, double delta)
	{
		AreEqual(expected, actual, delta, string.Empty, null);
	}

	public static void AreEqual(double expected, double actual, double delta, string message)
	{
		AreEqual(expected, actual, delta, message, null);
	}

	public static void AreEqual(double expected, double actual, double delta, string message, params object[] parameters)
	{
		if (Math.Abs(expected - actual) > delta)
		{
			string message2 = FrameworkMessages.AreEqualDeltaFailMsg((message == null) ? string.Empty : ReplaceNulls(message), expected.ToString(CultureInfo.CurrentCulture.NumberFormat), actual.ToString(CultureInfo.CurrentCulture.NumberFormat), delta.ToString(CultureInfo.CurrentCulture.NumberFormat));
			HandleFail("Assert.AreEqual", message2, parameters);
		}
	}

	public static void AreNotEqual(double notExpected, double actual, double delta)
	{
		AreNotEqual(notExpected, actual, delta, string.Empty, null);
	}

	public static void AreNotEqual(double notExpected, double actual, double delta, string message)
	{
		AreNotEqual(notExpected, actual, delta, message, null);
	}

	public static void AreNotEqual(double notExpected, double actual, double delta, string message, params object[] parameters)
	{
		if (Math.Abs(notExpected - actual) <= delta)
		{
			string message2 = FrameworkMessages.AreNotEqualDeltaFailMsg((message == null) ? string.Empty : ReplaceNulls(message), notExpected.ToString(CultureInfo.CurrentCulture.NumberFormat), actual.ToString(CultureInfo.CurrentCulture.NumberFormat), delta.ToString(CultureInfo.CurrentCulture.NumberFormat));
			HandleFail("Assert.AreNotEqual", message2, parameters);
		}
	}

	public static void AreEqual(string expected, string actual, bool ignoreCase)
	{
		AreEqual(expected, actual, ignoreCase, string.Empty, null);
	}

	public static void AreEqual(string expected, string actual, bool ignoreCase, string message)
	{
		AreEqual(expected, actual, ignoreCase, message, null);
	}

	public static void AreEqual(string expected, string actual, bool ignoreCase, string message, params object[] parameters)
	{
		AreEqual(expected, actual, ignoreCase, CultureInfo.InvariantCulture, message, parameters);
	}

	public static void AreEqual(string expected, string actual, bool ignoreCase, CultureInfo culture)
	{
		AreEqual(expected, actual, ignoreCase, culture, string.Empty, null);
	}

	public static void AreEqual(string expected, string actual, bool ignoreCase, CultureInfo culture, string message)
	{
		AreEqual(expected, actual, ignoreCase, culture, message, null);
	}

	public static void AreEqual(string expected, string actual, bool ignoreCase, CultureInfo culture, string message, params object[] parameters)
	{
		CheckParameterNotNull(culture, "Assert.AreEqual", "culture", string.Empty, new object[0]);
		CompareOptions options = (ignoreCase ? CompareOptions.IgnoreCase : CompareOptions.None);
		if (string.Compare(expected, actual, culture, options) != 0)
		{
			string message2 = ((ignoreCase || string.Compare(expected, actual, culture, CompareOptions.IgnoreCase) != 0) ? FrameworkMessages.AreEqualFailMsg((message == null) ? string.Empty : ReplaceNulls(message), ReplaceNulls(expected), ReplaceNulls(actual)) : FrameworkMessages.AreEqualCaseFailMsg((message == null) ? string.Empty : ReplaceNulls(message), ReplaceNulls(expected), ReplaceNulls(actual)));
			HandleFail("Assert.AreEqual", message2, parameters);
		}
	}

	public static void AreNotEqual(string notExpected, string actual, bool ignoreCase)
	{
		AreNotEqual(notExpected, actual, ignoreCase, string.Empty, null);
	}

	public static void AreNotEqual(string notExpected, string actual, bool ignoreCase, string message)
	{
		AreNotEqual(notExpected, actual, ignoreCase, message, null);
	}

	public static void AreNotEqual(string notExpected, string actual, bool ignoreCase, string message, params object[] parameters)
	{
		AreNotEqual(notExpected, actual, ignoreCase, CultureInfo.InvariantCulture, message, parameters);
	}

	public static void AreNotEqual(string notExpected, string actual, bool ignoreCase, CultureInfo culture)
	{
		AreNotEqual(notExpected, actual, ignoreCase, culture, string.Empty, null);
	}

	public static void AreNotEqual(string notExpected, string actual, bool ignoreCase, CultureInfo culture, string message)
	{
		AreNotEqual(notExpected, actual, ignoreCase, culture, message, null);
	}

	public static void AreNotEqual(string notExpected, string actual, bool ignoreCase, CultureInfo culture, string message, params object[] parameters)
	{
		CheckParameterNotNull(culture, "Assert.AreNotEqual", "culture", string.Empty, new object[0]);
		if (string.Compare(notExpected, actual, culture, ignoreCase ? CompareOptions.IgnoreCase : CompareOptions.None) == 0)
		{
			string message2 = FrameworkMessages.AreNotEqualFailMsg((message == null) ? string.Empty : ReplaceNulls(message), ReplaceNulls(notExpected), ReplaceNulls(actual));
			HandleFail("Assert.AreNotEqual", message2, parameters);
		}
	}

	public static void IsInstanceOfType(object value, Type expectedType)
	{
		IsInstanceOfType(value, expectedType, string.Empty, null);
	}

	public static void IsInstanceOfType(object value, Type expectedType, string message)
	{
		IsInstanceOfType(value, expectedType, message, null);
	}

	public static void IsInstanceOfType(object value, Type expectedType, string message, params object[] parameters)
	{
		if ((object)expectedType == null)
		{
			HandleFail("Assert.IsInstanceOfType", message, parameters);
		}
		if (!expectedType.IsInstanceOfType(value))
		{
			string message2 = FrameworkMessages.IsInstanceOfFailMsg((message == null) ? string.Empty : ReplaceNulls(message), expectedType.ToString(), (value == null) ? "(null)" : value.GetType().ToString());
			HandleFail("Assert.IsInstanceOfType", message2, parameters);
		}
	}

	public static void IsNotInstanceOfType(object value, Type wrongType)
	{
		IsNotInstanceOfType(value, wrongType, string.Empty, null);
	}

	public static void IsNotInstanceOfType(object value, Type wrongType, string message)
	{
		IsNotInstanceOfType(value, wrongType, message, null);
	}

	public static void IsNotInstanceOfType(object value, Type wrongType, string message, params object[] parameters)
	{
		if ((object)wrongType == null)
		{
			HandleFail("Assert.IsNotInstanceOfType", message, parameters);
		}
		if (value != null && wrongType.IsInstanceOfType(value))
		{
			string message2 = FrameworkMessages.IsNotInstanceOfFailMsg((message == null) ? string.Empty : ReplaceNulls(message), wrongType.ToString(), value.GetType().ToString());
			HandleFail("Assert.IsNotInstanceOfType", message2, parameters);
		}
	}

	public static void Fail()
	{
		Fail(string.Empty, null);
	}

	public static void Fail(string message)
	{
		Fail(message, null);
	}

	public static void Fail(string message, params object[] parameters)
	{
		HandleFail("Assert.Fail", message, parameters);
	}

	public static void Inconclusive()
	{
		Inconclusive(string.Empty, null);
	}

	public static void Inconclusive(string message)
	{
		Inconclusive(message, null);
	}

	public static void Inconclusive(string message, params object[] parameters)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(message))
		{
			text = ((parameters != null) ? string.Format(CultureInfo.CurrentCulture, ReplaceNulls(message), parameters) : ReplaceNulls(message));
		}
		throw new AssertInconclusiveException(FrameworkMessages.AssertionFailed("Assert.Inconclusive", text));
	}

	internal static void HandleFail(string assertionName, string message, params object[] parameters)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(message))
		{
			text = ((parameters != null) ? string.Format(CultureInfo.CurrentCulture, ReplaceNulls(message), parameters) : ReplaceNulls(message));
		}
		throw new AssertFailedException(FrameworkMessages.AssertionFailed(assertionName, text));
	}

	internal static void CheckParameterNotNull(object param, string assertionName, string parameterName, string message, params object[] parameters)
	{
		if (param == null)
		{
			HandleFail(assertionName, FrameworkMessages.NullParameterToAssert(parameterName, message), parameters);
		}
	}

	internal static string ReplaceNulls(object input)
	{
		if (input == null)
		{
			return "(null)".ToString();
		}
		string text = input.ToString();
		if (text == null)
		{
			return "(object)".ToString();
		}
		return ReplaceNullChars(text);
	}

	public static string ReplaceNullChars(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < input.Length; i++)
		{
			if (input[i] == '\0')
			{
				list.Add(i);
			}
		}
		if (list.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder(input.Length + list.Count);
			int num = 0;
			foreach (int item in list)
			{
				stringBuilder.Append(input.Substring(num, item - num));
				stringBuilder.Append("\\0");
				num = item + 1;
			}
			stringBuilder.Append(input.Substring(num));
			return stringBuilder.ToString();
		}
		return input;
	}
}

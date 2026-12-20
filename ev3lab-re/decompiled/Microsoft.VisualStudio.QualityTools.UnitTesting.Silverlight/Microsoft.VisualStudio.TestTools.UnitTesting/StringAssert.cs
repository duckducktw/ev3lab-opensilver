using System;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting.Resources;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

public static class StringAssert
{
	public static void Contains(string value, string substring)
	{
		Contains(value, substring, string.Empty, null);
	}

	public static void Contains(string value, string substring, string message)
	{
		Contains(value, substring, message, null);
	}

	public static void Contains(string value, string substring, string message, params object[] parameters)
	{
		Assert.CheckParameterNotNull(value, "StringAssert.Contains", "value", string.Empty, new object[0]);
		Assert.CheckParameterNotNull(substring, "StringAssert.Contains", "substring", string.Empty, new object[0]);
		if (0 > value.IndexOf(substring, StringComparison.Ordinal))
		{
			string message2 = FrameworkMessages.ContainsFail(value, substring, message);
			Assert.HandleFail("StringAssert.Contains", message2, parameters);
		}
	}

	public static void StartsWith(string value, string substring)
	{
		StartsWith(value, substring, string.Empty, null);
	}

	public static void StartsWith(string value, string substring, string message)
	{
		StartsWith(value, substring, message, null);
	}

	public static void StartsWith(string value, string substring, string message, params object[] parameters)
	{
		Assert.CheckParameterNotNull(value, "StringAssert.StartsWith", "value", string.Empty, new object[0]);
		Assert.CheckParameterNotNull(substring, "StringAssert.StartsWith", "substring", string.Empty, new object[0]);
		if (!value.StartsWith(substring, StringComparison.Ordinal))
		{
			string message2 = FrameworkMessages.StartsWithFail(value, substring, message);
			Assert.HandleFail("StringAssert.StartsWith", message2, parameters);
		}
	}

	public static void EndsWith(string value, string substring)
	{
		EndsWith(value, substring, string.Empty, null);
	}

	public static void EndsWith(string value, string substring, string message)
	{
		EndsWith(value, substring, message, null);
	}

	public static void EndsWith(string value, string substring, string message, params object[] parameters)
	{
		Assert.CheckParameterNotNull(value, "StringAssert.EndsWith", "value", string.Empty, new object[0]);
		Assert.CheckParameterNotNull(substring, "StringAssert.EndsWith", "substring", string.Empty, new object[0]);
		if (!value.EndsWith(substring, StringComparison.Ordinal))
		{
			string message2 = FrameworkMessages.EndsWithFail(value, substring, message);
			Assert.HandleFail("StringAssert.EndsWith", message2, parameters);
		}
	}

	public static void Matches(string value, Regex pattern)
	{
		Matches(value, pattern, string.Empty, null);
	}

	public static void Matches(string value, Regex pattern, string message)
	{
		Matches(value, pattern, message, null);
	}

	public static void Matches(string value, Regex pattern, string message, params object[] parameters)
	{
		Assert.CheckParameterNotNull(value, "StringAssert.Matches", "value", string.Empty, new object[0]);
		Assert.CheckParameterNotNull(pattern, "StringAssert.Matches", "pattern", string.Empty, new object[0]);
		if (!pattern.IsMatch(value))
		{
			string message2 = FrameworkMessages.IsMatchFail(value, pattern, message);
			Assert.HandleFail("StringAssert.Matches", message2, parameters);
		}
	}

	public static void DoesNotMatch(string value, Regex pattern)
	{
		DoesNotMatch(value, pattern, string.Empty, null);
	}

	public static void DoesNotMatch(string value, Regex pattern, string message)
	{
		DoesNotMatch(value, pattern, message, null);
	}

	public static void DoesNotMatch(string value, Regex pattern, string message, params object[] parameters)
	{
		Assert.CheckParameterNotNull(value, "StringAssert.DoesNotMatch", "value", string.Empty, new object[0]);
		Assert.CheckParameterNotNull(pattern, "StringAssert.DoesNotMatch", "pattern", string.Empty, new object[0]);
		if (pattern.IsMatch(value))
		{
			string message2 = FrameworkMessages.IsNotMatchFail(value, pattern, message);
			Assert.HandleFail("StringAssert.DoesNotMatch", message2, parameters);
		}
	}
}

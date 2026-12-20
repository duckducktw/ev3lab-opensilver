using System;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NationalInstruments.Core.TestUtilities;

public static class UnitTestLogger
{
	private static bool _omitPrefixAndSuffix;

	public static void LogResult(TestContext context, string resultMessage)
	{
		context?.WriteLine(resultMessage, new object[0]);
	}

	public static void LogPerformanceTestPrefix(TestContext context)
	{
		_omitPrefixAndSuffix = true;
		string format = "BEGIN DATA";
		context?.WriteLine(format, new object[0]);
	}

	public static void LogPerformanceTestSuffix(TestContext context)
	{
		_omitPrefixAndSuffix = false;
		string format = "END DATA";
		context?.WriteLine(format, new object[0]);
	}

	public static void LogResult(TestContext context, params TestTimer[] timers)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!_omitPrefixAndSuffix)
		{
			stringBuilder.AppendLine("BEGIN DATA");
		}
		foreach (TestTimer testTimer in timers)
		{
			stringBuilder.AppendLine(testTimer.Name + ": " + testTimer.GetTotalElapsedTime() + " ms");
		}
		if (!_omitPrefixAndSuffix)
		{
			stringBuilder.AppendLine("END DATA");
		}
		string text = stringBuilder.ToString();
		if (text.Length > 0)
		{
			text = text.Substring(0, text.Length - Environment.NewLine.Length);
			context?.WriteLine(text, new object[0]);
		}
	}

	public static void LogResultLaps(TestContext context, params TestTimer[] timers)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!_omitPrefixAndSuffix)
		{
			stringBuilder.AppendLine("BEGIN DATA");
		}
		foreach (TestTimer testTimer in timers)
		{
			stringBuilder.Append(testTimer.Name + ":");
			bool flag = false;
			foreach (int elapsedTime in testTimer.GetElapsedTimes())
			{
				stringBuilder.Append(flag ? ", " : " ");
				flag = true;
				stringBuilder.Append(elapsedTime.ToString());
				stringBuilder.Append(" ms");
			}
			stringBuilder.AppendLine();
		}
		if (!_omitPrefixAndSuffix)
		{
			stringBuilder.AppendLine("END DATA");
		}
		string text = stringBuilder.ToString();
		if (text.Length > 0)
		{
			text = text.Substring(0, text.Length - Environment.NewLine.Length);
			context?.WriteLine(text, new object[0]);
		}
	}
}

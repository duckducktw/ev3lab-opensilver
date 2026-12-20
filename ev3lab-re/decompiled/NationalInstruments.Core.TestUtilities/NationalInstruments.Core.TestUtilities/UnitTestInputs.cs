using System;

namespace NationalInstruments.Core.TestUtilities;

public static class UnitTestInputs
{
	public static string GetTestParameter(string testName, string key)
	{
		if (key == "IterationCount")
		{
			return "10";
		}
		throw new ArgumentException("Unknown key");
	}
}

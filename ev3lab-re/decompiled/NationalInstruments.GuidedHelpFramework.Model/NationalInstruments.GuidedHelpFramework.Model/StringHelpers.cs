using System;
using System.Collections.Generic;
using System.Text;

namespace NationalInstruments.GuidedHelpFramework.Model;

public static class StringHelpers
{
	public static string[] SplitWithEscape(this string input, char separator, char escape)
	{
		if (separator == escape)
		{
			throw new ArgumentException("separator and escape must be different");
		}
		if (input == null)
		{
			return null;
		}
		List<string> list = new List<string>();
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < input.Length; i++)
		{
			if (!flag && input[i] == escape)
			{
				flag = true;
				continue;
			}
			if (flag || input[i] != separator)
			{
				stringBuilder.Append(input[i]);
			}
			else
			{
				list.Add(stringBuilder.ToString());
				stringBuilder.Clear();
			}
			flag = false;
		}
		list.Add(stringBuilder.ToString());
		return list.ToArray();
	}

	public static string ConcatenateToEncodedBase(string alreadyEncodedBase, IEnumerable<string> inputsToEncode, char separator, char escapeCharacter)
	{
		StringBuilder stringBuilder = new StringBuilder(alreadyEncodedBase);
		foreach (string item in inputsToEncode)
		{
			stringBuilder.Append(separator);
			StringBuilder stringBuilder2 = new StringBuilder();
			string text = item;
			foreach (char c in text)
			{
				if (c == separator || c == escapeCharacter)
				{
					stringBuilder2.Append(escapeCharacter);
				}
				stringBuilder2.Append(c);
			}
			stringBuilder.Append(stringBuilder2.ToString());
		}
		return stringBuilder.ToString();
	}
}

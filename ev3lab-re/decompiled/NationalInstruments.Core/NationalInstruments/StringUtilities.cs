using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NationalInstruments;

public static class StringUtilities
{
	public static string CamelCaseString(this string value)
	{
		value.VerifyArgumentIsNotNullOrEmpty("value");
		string text = value;
		if (char.IsUpper(text[0]))
		{
			text = char.ToLower(text[0], CultureInfo.InvariantCulture) + text.Substring(1);
		}
		return text;
	}

	public static string RemoveWhiteSpace(this string value)
	{
		value.VerifyArgumentIsNotNullOrEmpty("value");
		while (value.Contains(" "))
		{
			int startIndex = value.IndexOf(' ');
			value = value.Remove(startIndex, 1);
		}
		return value;
	}

	public static string MakeFilenameFilter(this string documentTypeName, string fileExtension)
	{
		return documentTypeName.MakeFilenameFilterMultipleExtensions(fileExtension);
	}

	public static string MakeFilenameFilterMultipleExtensions(this string documentTypeName, params string[] fileExtensions)
	{
		List<string> values = fileExtensions.Select((string t) => "*" + t).ToList();
		string text = string.Join(", ", values);
		string text2 = string.Join(";", values);
		return string.Format(CultureInfo.CurrentCulture, "{0} ({1})|{2}", new object[3] { documentTypeName, text, text2 });
	}

	public static string GetFilenameExtension(this string fileFilter)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(fileFilter))
		{
			int num = fileFilter.LastIndexOf('.');
			if (num > -1)
			{
				result = fileFilter.Substring(num);
			}
		}
		return result;
	}

	public static string AddPathExtensionIfNeeded(this string storagePath, string fileFilter)
	{
		if (!string.IsNullOrEmpty(storagePath) && !string.IsNullOrEmpty(fileFilter))
		{
			string filenameExtension = fileFilter.GetFilenameExtension();
			if (!string.IsNullOrEmpty(filenameExtension) && !storagePath.EndsWith(filenameExtension, StringComparison.OrdinalIgnoreCase))
			{
				storagePath += filenameExtension;
			}
		}
		return storagePath;
	}
}

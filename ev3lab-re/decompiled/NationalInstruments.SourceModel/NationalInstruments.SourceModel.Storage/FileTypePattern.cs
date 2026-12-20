using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace NationalInstruments.SourceModel.Storage;

public class FileTypePattern
{
	public string Description { get; private set; }

	public string ExtensionPattern { get; private set; }

	public string Extension { get; private set; }

	public FileTypePattern(string description, string extensionPattern)
	{
		Description = description;
		ExtensionPattern = extensionPattern;
		Match match = Regex.Match(extensionPattern, "^.*\\.(?<ext>\\w+|\\*)$");
		if (!match.Success)
		{
			throw new NotSupportedException("Unsupported extension pattern");
		}
		Extension = match.Groups["ext"].Value;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public static List<FileTypePattern> CreateList(string pattern, bool showAllFilesOption)
	{
		string[] array = new string[0];
		if (!string.IsNullOrEmpty(pattern))
		{
			array = pattern.Split(new char[1] { '|' });
			if (array.Length % 2 != 0)
			{
				throw new ArgumentException("Invalid file filter");
			}
		}
		List<FileTypePattern> list = new List<FileTypePattern>();
		for (int i = 0; i < array.Length; i += 2)
		{
			list.Add(new FileTypePattern(array[i], array[i + 1]));
		}
		if (showAllFilesOption)
		{
			list.Add(new FileTypePattern("All Files (*.*)", "*.*"));
		}
		return list;
	}
}

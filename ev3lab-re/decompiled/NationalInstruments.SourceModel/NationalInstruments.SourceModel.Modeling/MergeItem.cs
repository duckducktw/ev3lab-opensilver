using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using NationalInstruments.Composition;

namespace NationalInstruments.SourceModel.Modeling;

public class MergeItem
{
	private List<string> _parameterReplacements;

	public DPath InsertPath { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "MOC", Justification = "TODO")]
	public string MOCCode { get; private set; }

	public bool IsPrimary { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<string> ParameterReplacements => _parameterReplacements;

	public Dictionary<string, string> CustomKeys { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "moc", Justification = "TODO")]
	public MergeItem(DPath insertPath, string mocCode, bool isPrimary)
	{
		InsertPath = insertPath;
		MOCCode = mocCode;
		IsPrimary = isPrimary;
		MOCCode = MOCCode.Replace("{", "{{");
		MOCCode = MOCCode.Replace("}", "}}");
		MOCCode = MOCCode.Replace("&lt;%", "<%");
		MOCCode = MOCCode.Replace("%&gt;", "%>");
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "moc", Justification = "TODO")]
	public MergeItem(DPath insertPath, string mocCode, bool isPrimary, Dictionary<string, string> customKeys)
		: this(insertPath, mocCode, isPrimary)
	{
		CustomKeys = customKeys;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "MOC", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "moc", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public ModelParserResult ParseMOCCode(string mocCode, ICompositionHost host)
	{
		SourceFileParser sourceFileParser = host.CreateInstance<SourceFileParser>();
		return sourceFileParser.ParseTopLevelElement(mocCode);
	}

	public void DetermineParameterUsages()
	{
		Regex regex = new Regex("<%.*?%>");
		MatchCollection matchCollection = regex.Matches(MOCCode);
		_parameterReplacements = new List<string>();
		int num = 0;
		foreach (Match item in matchCollection)
		{
			if (!item.Success)
			{
				continue;
			}
			foreach (object capture in item.Captures)
			{
				string text = capture.ToString().Substring(3, capture.ToString().Length - 6);
				text = text.Replace("{{", "{").Replace("}}", "}");
				_parameterReplacements.Add(text);
				MOCCode = MOCCode.Replace(capture.ToString(), "{" + num.ToString(CultureInfo.InvariantCulture) + "}");
				num++;
			}
		}
	}

	internal string ReplaceTagsInMOCCode(List<string> replacements)
	{
		return string.Format((IFormatProvider?)CultureInfo.InvariantCulture, MOCCode, (object?[])replacements.ToArray());
	}
}

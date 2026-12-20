using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Envoys;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
public class ExcludingKeywordsAttribute : Attribute
{
	private string _excludingKeywords;

	public string ExcludingKeywords => _excludingKeywords;

	public ExcludingKeywordsAttribute(string excludingKeywords)
	{
		_excludingKeywords = excludingKeywords;
	}
}

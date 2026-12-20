using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Envoys;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
[MetadataAttribute]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class BindsToKeywordsAttribute : Attribute
{
	private string _keywords;

	public string BindsToKeywords => _keywords;

	public BindsToKeywordsAttribute(string bindsToKeywords)
	{
		_keywords = bindsToKeywords;
	}
}

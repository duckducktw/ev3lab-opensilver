using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
public class StaticTargetedKeywordsAttribute : Attribute
{
	private readonly string _staticTargetedKeywords;

	public string StaticTargetedKeywords => _staticTargetedKeywords;

	public StaticTargetedKeywordsAttribute(string staticTargetedKeywords)
	{
		_staticTargetedKeywords = staticTargetedKeywords;
	}
}

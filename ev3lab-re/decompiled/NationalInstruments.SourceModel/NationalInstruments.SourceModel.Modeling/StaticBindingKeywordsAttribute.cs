using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class StaticBindingKeywordsAttribute : Attribute
{
	private readonly string _staticBindingKeywords;

	public string StaticBindingKeywords => _staticBindingKeywords;

	public StaticBindingKeywordsAttribute(string staticBindingKeywords)
	{
		_staticBindingKeywords = staticBindingKeywords;
	}
}

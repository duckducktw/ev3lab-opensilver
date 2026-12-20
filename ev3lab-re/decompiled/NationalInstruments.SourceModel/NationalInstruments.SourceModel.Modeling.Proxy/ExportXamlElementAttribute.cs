using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[MetadataAttribute]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Class)]
public class ExportXamlElementAttribute : ExportAttribute
{
	public string XamlTypeName { get; private set; }

	public ExportXamlElementAttribute(string xamlTypeName)
		: base(typeof(XamlElement))
	{
		XamlTypeName = xamlTypeName;
	}
}

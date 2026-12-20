using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[AttributeUsage(AttributeTargets.Class)]
[MetadataAttribute]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class ExportPropertyValidatorAttribute : ExportAttribute
{
	public string ElementName { get; private set; }

	public string ElementNamespace { get; private set; }

	public ExportPropertyValidatorAttribute(string elementName, string elementNamespace)
		: base(typeof(IPropertyValidator))
	{
		ElementName = elementName;
		ElementNamespace = elementNamespace;
	}
}

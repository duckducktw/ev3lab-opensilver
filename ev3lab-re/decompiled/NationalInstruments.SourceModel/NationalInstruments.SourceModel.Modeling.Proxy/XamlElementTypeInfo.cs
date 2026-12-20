using System;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public sealed class XamlElementTypeInfo
{
	public Type ElementType { get; private set; }

	public string ElementName { get; private set; }

	public string ElementNamespace { get; private set; }

	internal XamlElementTypeInfo(Type elementType, string elementName, string elementNamespace)
	{
		ElementType = elementType;
		ElementName = elementName;
		ElementNamespace = elementNamespace;
	}
}

using System;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[ExportXamlElement("NationalInstruments.SourceModel.Modeling.Proxy.UnknownControl")]
public class UnknownXamlElement : XamlElement
{
	private string _typeName;

	internal override string ElementName
	{
		get
		{
			return _typeName;
		}
		set
		{
			_typeName = value;
		}
	}

	internal string ElementNamespace { get; set; }

	public override XamlElementTypeInfo GetTypeInfo(XamlGeneratingHints hints)
	{
		Type elementType = ((hints.OptionFromHints() == XamlGeneratorOption.DesignTime) ? ReflectedType : CompileTimeType);
		return new XamlElementTypeInfo(elementType, ElementName, ElementNamespace);
	}
}

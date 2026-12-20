namespace NationalInstruments.SourceModel.Modeling.Proxy;

public interface IXamlElementGenerator
{
	void GenerateXamlElement(XamlModelGenerator generator, XamlElement xamlElement, XamlGeneratingHints hints);
}

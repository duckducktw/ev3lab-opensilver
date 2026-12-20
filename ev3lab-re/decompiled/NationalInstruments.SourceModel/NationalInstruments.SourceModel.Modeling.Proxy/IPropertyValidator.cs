namespace NationalInstruments.SourceModel.Modeling.Proxy;

public interface IPropertyValidator
{
	void ValidateProperties(TypelessXamlElement elementToValidate);
}

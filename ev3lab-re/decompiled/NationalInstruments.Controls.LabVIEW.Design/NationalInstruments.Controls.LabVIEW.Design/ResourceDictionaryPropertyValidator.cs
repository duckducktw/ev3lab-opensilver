using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

[ExportPropertyValidator("ResourceDictionary", "http://schemas.microsoft.com/winfx/2006/xaml/presentation")]
public class ResourceDictionaryPropertyValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		NameWithNamespace key = new NameWithNamespace("ResourceDictionary.MergedDictionaries", "http://schemas.microsoft.com/winfx/2006/xaml/presentation");
		if (elementToValidate.ElementPropertyValues.TryGetValue(key, out var _))
		{
			elementToValidate.ElementPropertyValues.Remove(key);
		}
	}
}

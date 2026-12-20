using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.Composition;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
[SuppressMessage("Microsoft.Design", "CA1035:ICollectionImplementationsHaveStronglyTypedMembers", Justification = "Doesn'tneedtobestronglytyped.")]
public class ResourceDictionaryModelElement : DictionaryModelElement
{
	internal ResourceDictionaryModelElement()
	{
	}

	protected override void InitializeFromXamlElementModelProperty(ICompositionHost host, XamlElement oldModel)
	{
		base.InitializeFromXamlElementModelProperty(host, oldModel);
		ResourceDictionaryModelElement resourceDictionaryModelElement = (ResourceDictionaryModelElement)oldModel;
		object[] array = resourceDictionaryModelElement.Keys.ToArray();
		foreach (object key in array)
		{
			XamlElement value = resourceDictionaryModelElement[key];
			resourceDictionaryModelElement.Remove(key);
			base[key] = value;
		}
	}
}

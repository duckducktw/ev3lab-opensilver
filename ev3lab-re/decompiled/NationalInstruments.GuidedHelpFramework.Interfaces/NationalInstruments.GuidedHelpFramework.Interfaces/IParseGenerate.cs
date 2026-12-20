using System.Collections.ObjectModel;

namespace NationalInstruments.GuidedHelpFramework.Interfaces;

public interface IParseGenerate
{
	bool TryParse(Collection<AttributeValue> attributeValues);

	Collection<AttributeValue> Generate();
}

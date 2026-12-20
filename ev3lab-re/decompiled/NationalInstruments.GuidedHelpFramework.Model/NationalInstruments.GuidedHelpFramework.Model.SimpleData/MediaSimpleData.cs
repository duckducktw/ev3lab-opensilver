using System.Collections.ObjectModel;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

public class MediaSimpleData : AbstractSimpleData, IParseGenerate
{
	public override string Version => "0";

	public MediaSimpleData()
	{
		UniqueID = "Media";
	}

	public bool TryParse(Collection<AttributeValue> attributeValues)
	{
		return true;
	}

	public Collection<AttributeValue> Generate()
	{
		return new Collection<AttributeValue>();
	}
}

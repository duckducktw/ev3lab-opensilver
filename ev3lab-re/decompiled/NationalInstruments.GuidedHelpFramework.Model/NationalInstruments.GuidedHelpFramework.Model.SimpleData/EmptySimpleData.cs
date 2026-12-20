using System.Collections.ObjectModel;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

public class EmptySimpleData : AbstractSimpleData, IParseGenerate
{
	public override string Version => "0";

	public EmptySimpleData()
	{
		UniqueID = "Empty";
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

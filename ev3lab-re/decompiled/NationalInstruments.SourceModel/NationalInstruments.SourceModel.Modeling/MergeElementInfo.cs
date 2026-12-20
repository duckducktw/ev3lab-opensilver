namespace NationalInstruments.SourceModel.Modeling;

public class MergeElementInfo : MergeItemInfo
{
	public PropertyContext PropertyContext { get; set; }

	public IModelGeneratorContext WiringContext { get; set; }

	public Element Element { get; set; }

	public bool ParameterizeQualifiedObjects { get; set; }

	public MergeElementInfo(Element element)
	{
		Element = element;
		ParameterizeQualifiedObjects = false;
	}
}

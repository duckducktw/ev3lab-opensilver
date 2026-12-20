namespace NationalInstruments.GuidedHelpFramework.Interfaces;

public class AttributeValue
{
	public string Attribute { get; set; }

	public string Value { get; set; }

	public AttributeValue(string attribute, string value)
	{
		Attribute = attribute;
		Value = value;
	}
}

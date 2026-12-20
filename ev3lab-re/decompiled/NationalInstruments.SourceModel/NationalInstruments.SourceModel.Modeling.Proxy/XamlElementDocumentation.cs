namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class XamlElementDocumentation : Documentation
{
	private string InstancePropertyName { get; set; }

	private XamlElement XamlElement => Owner as XamlElement;

	public override string InstanceName
	{
		get
		{
			if (string.IsNullOrEmpty(InstancePropertyName))
			{
				return base.InstanceName;
			}
			return XamlElement.GetValueProperty(new PropertyIdentifier(InstancePropertyName)) as string;
		}
	}

	public XamlElementDocumentation(XamlElement owner)
		: base(owner)
	{
	}

	public XamlElementDocumentation(XamlElement owner, string instancePropertyName)
		: base(owner)
	{
		InstancePropertyName = instancePropertyName;
	}
}

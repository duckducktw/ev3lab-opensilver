namespace NationalInstruments.SourceModel.Modeling.Proxy;

public sealed class NameMappingRule
{
	public string OldXmlns { get; set; }

	public string NewXmlns { get; set; }

	public string OldName { get; set; }

	public string NewName { get; set; }

	public bool Match(NameWithNamespace name)
	{
		if ((OldXmlns != null || OldName != null) && (OldXmlns == null || OldXmlns == name.Namespace))
		{
			if (OldName != null)
			{
				return OldName == name.Name;
			}
			return true;
		}
		return false;
	}

	public bool MatchNamespace(NameWithNamespace name)
	{
		if (OldName == null && OldXmlns != null)
		{
			return name.Namespace == OldXmlns;
		}
		return false;
	}

	public NameWithNamespace Replace(NameWithNamespace name)
	{
		if (NewXmlns != null || NewName != null)
		{
			return new NameWithNamespace(NewName ?? name.Name, NewXmlns ?? name.Namespace);
		}
		return name;
	}
}

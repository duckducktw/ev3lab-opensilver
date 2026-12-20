using System.Collections.Generic;

namespace NationalInstruments.Web.NiDotComServices.Features;

public class LicensedWebFeature
{
	public string Name { get; private set; }

	public IDictionary<string, string> Attributes { get; private set; }

	public LicensedWebFeature(string name, IDictionary<string, string> attributes)
	{
		Name = name;
		Attributes = attributes;
	}
}

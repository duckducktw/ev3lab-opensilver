using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling;

public class CloneResult
{
	public Element Element { get; private set; }

	public IEnumerable<WireDescription> WireDescriptions { get; private set; }

	internal CloneResult(Element element, IEnumerable<WireDescription> wireDescriptions)
	{
		Element = element;
		WireDescriptions = wireDescriptions;
	}
}

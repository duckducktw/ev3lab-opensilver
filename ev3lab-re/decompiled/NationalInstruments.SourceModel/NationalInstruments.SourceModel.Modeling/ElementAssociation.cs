using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling;

public sealed class ElementAssociation
{
	public IEnumerable<Element> AssociatedElements { get; set; }

	public PropertyContext Context { get; set; }
}

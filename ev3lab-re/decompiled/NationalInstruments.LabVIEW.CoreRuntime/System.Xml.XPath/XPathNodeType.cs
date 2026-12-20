using System.Diagnostics.CodeAnalysis;

namespace System.Xml.XPath;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public enum XPathNodeType
{
	Root,
	Element,
	Attribute,
	Namespace,
	Text,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Whitespace", Justification = "TODO")]
	SignificantWhitespace,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Whitespace", Justification = "TODO")]
	Whitespace,
	ProcessingInstruction,
	Comment,
	All
}

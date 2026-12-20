using System.Xml;

namespace NationalInstruments.GuidedHelpFramework.Interfaces;

public interface IParseGenerateRaw
{
	bool TryParse(XmlReader xmlReader);

	void Generate(XmlWriter xmlWriter);
}

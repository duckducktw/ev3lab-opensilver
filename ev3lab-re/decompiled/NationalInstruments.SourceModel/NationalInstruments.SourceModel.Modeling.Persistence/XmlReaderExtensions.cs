using System.Xml;

namespace NationalInstruments.SourceModel.Modeling.Persistence;

public static class XmlReaderExtensions
{
	public static void SkipToEnd(this XmlReader reader)
	{
		if (!reader.IsEmptyElement)
		{
			reader.Read();
			while (reader.NodeType != XmlNodeType.EndElement)
			{
				reader.Skip();
			}
		}
	}
}

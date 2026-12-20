using System.ComponentModel.Composition;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.ExternalFileSupport.Modeling;

[Export(typeof(IModelParser))]
[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ParserNamespace", "http://www.ni.com/ExternalFile.xsd")]
public class ExternalFileTypeParser : XmlModelParser
{
	[Import]
	public ICompositionHost Host { get; set; }

	protected override bool OnParse()
	{
		if (XmlReader.NodeType != XmlNodeType.Element)
		{
			return false;
		}
		if (!XmlReader.IsStartElement("ExternalFile"))
		{
			return false;
		}
		ExternalFileType externalFileType = Host.CreateInstance<ExternalFileType>();
		while (XmlReader.Read())
		{
			if (XmlReader.NodeType == XmlNodeType.EndElement)
			{
				if (XmlReader.Name == "ExternalFile")
				{
					break;
				}
			}
			else if (XmlReader.Name == "RelativeStoragePath")
			{
				if (!XmlReader.IsEmptyElement)
				{
					XmlReader.Read();
				}
				externalFileType.RelativeFilePath = XmlReader.Value;
			}
			else if (XmlReader.Name == "StoragePath")
			{
				if (!XmlReader.IsEmptyElement)
				{
					XmlReader.Read();
				}
				externalFileType.LastKnownGoodFullFilePath = XmlReader.Value;
			}
		}
		Result.RootElement = externalFileType;
		return true;
	}
}

using System.ComponentModel.Composition;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Envoys;

[Export(typeof(IModelParser))]
[ExportMetadata("ParserNamespace", "http://www.ni.com/LoaderDefinition.xsd")]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class LoaderDefinitionParser : XmlModelParser
{
	[Import]
	public ICompositionHost Host { get; set; }

	protected override bool OnParse()
	{
		if (XmlReader.NodeType != XmlNodeType.Element)
		{
			return false;
		}
		if (!XmlReader.IsStartElement("LoaderDefinition"))
		{
			return false;
		}
		string identifier = null;
		string location = null;
		string text = null;
		while (XmlReader.Read())
		{
			if (XmlReader.NodeType == XmlNodeType.EndElement)
			{
				if (XmlReader.Name == "LoaderDefinition")
				{
					break;
				}
			}
			else if (XmlReader.Name == "Type")
			{
				XmlReader.Read();
				text = XmlReader.Value;
			}
			else if (XmlReader.Name == "Name")
			{
				XmlReader.Read();
				identifier = XmlReader.Value;
			}
			else if (XmlReader.Name == "Location" && !XmlReader.IsEmptyElement)
			{
				XmlReader.Read();
				location = XmlReader.Value;
			}
		}
		if (text == "FolderLoaderDefinition")
		{
			FolderLoaderDefinition folderLoaderDefinition = Host.CreateInstance<FolderLoaderDefinition>();
			folderLoaderDefinition.Name = new QualifiedName(identifier);
			folderLoaderDefinition.Location = location;
			Result.RootElement = folderLoaderDefinition;
		}
		else
		{
			AssemblyLoaderDefinition assemblyLoaderDefinition = Host.CreateInstance<AssemblyLoaderDefinition>();
			assemblyLoaderDefinition.Name = new QualifiedName(identifier);
			assemblyLoaderDefinition.Location = location;
			Result.RootElement = assemblyLoaderDefinition;
		}
		return true;
	}
}

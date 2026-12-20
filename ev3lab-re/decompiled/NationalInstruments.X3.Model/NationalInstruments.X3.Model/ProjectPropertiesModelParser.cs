using System.ComponentModel.Composition;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.X3.Model;

[Export(typeof(IModelParser))]
[ExportMetadata("ParserNamespace", "http://www.ni.com/X3ProjectPropertiesModel.xsd")]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class ProjectPropertiesModelParser : XmlModelParser
{
	[Import]
	public ICompositionHost Host { get; set; }

	protected override bool OnParse()
	{
		if (XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName == "DaisyChainMode")
		{
			ProjectPropertiesModel projectPropertiesModel = Host.CreateInstance<ProjectPropertiesModel>();
			if (bool.TryParse(XmlReader.GetAttribute("On"), out var result))
			{
				projectPropertiesModel.DaisyChainMode = result;
			}
			if (!XmlReader.IsEmptyElement)
			{
				XmlReader.Read();
			}
			Result.RootElement = projectPropertiesModel;
			return true;
		}
		return false;
	}
}

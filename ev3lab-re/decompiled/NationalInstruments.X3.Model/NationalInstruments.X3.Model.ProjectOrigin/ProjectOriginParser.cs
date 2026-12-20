using System.ComponentModel.Composition;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.X3.Model.ProjectOrigin;

[Export(typeof(IModelParser))]
[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ParserNamespace", "http://www.ni.com/X3ProjectOrigin.xsd")]
public class ProjectOriginParser : XmlModelParser
{
	[Import]
	public ICompositionHost Host { get; set; }

	protected override bool OnParse()
	{
		if (XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName == "ProjectOrigin")
		{
			ProjectOriginModel projectOriginModel = Host.CreateInstance<ProjectOriginModel>();
			projectOriginModel.Origin = XmlReader.GetAttribute("Path");
			if (!XmlReader.IsEmptyElement)
			{
				XmlReader.Read();
			}
			Result.RootElement = projectOriginModel;
			return true;
		}
		return false;
	}
}

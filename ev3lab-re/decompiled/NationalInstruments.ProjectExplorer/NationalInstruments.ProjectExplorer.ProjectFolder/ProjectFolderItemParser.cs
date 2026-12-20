using System.ComponentModel.Composition;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.ProjectExplorer.ProjectFolder;

[Export(typeof(IModelParser))]
[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ParserNamespace", "http://www.ni.com/ProjectFolder.xsd")]
public class ProjectFolderItemParser : XmlModelParser
{
	[Import]
	public ICompositionHost Host { get; set; }

	protected override bool OnParse()
	{
		if (XmlReader.IsStartElement("ProjectFolder"))
		{
			ProjectFolderData projectFolderData = Host.CreateInstance<ProjectFolderData>();
			string attribute = XmlReader.GetAttribute("QualifiedName");
			string attribute2 = XmlReader.GetAttribute("ContainerType");
			if (!string.IsNullOrEmpty(attribute) && attribute2 != null)
			{
				projectFolderData.Name = new QualifiedName(attribute);
				if (attribute2 == ProjectFolderContainerType.Folder.ToString())
				{
					projectFolderData.Init(ProjectFolderContainerType.Folder);
				}
				else
				{
					projectFolderData.Init(ProjectFolderContainerType.TypeFilteredFolder);
				}
				Result.RootElement = projectFolderData;
				return true;
			}
		}
		return false;
	}
}

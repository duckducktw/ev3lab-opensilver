using System.ComponentModel.Composition;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.ProjectExplorer.Modeling;

[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ParserNamespace", "http://www.ni.com/ProjectData.xsd")]
[Export(typeof(IModelParser))]
public class ProjectDataManagerParser : XmlModelParser
{
	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	protected override bool OnParse()
	{
		if (XmlReader.NodeType != XmlNodeType.Element)
		{
			return false;
		}
		if (!XmlReader.IsStartElement("ProjectExplorer"))
		{
			return false;
		}
		ProjectDataManager projectDataManager = Host.CreateInstance<ProjectDataManager>();
		projectDataManager.Name = new QualifiedName("ProjectExplorer");
		XmlReader.Read();
		ParseProjectRoots(projectDataManager);
		Result.RootElement = projectDataManager;
		return true;
	}

	private void ParseProjectRoots(ProjectDataManager dataManager)
	{
		if (XmlReader.IsStartElement("ProjectRootItem"))
		{
			ProjectRootDataItem projectRootDataItem = new ProjectRootDataItem(dataManager.Name, dataManager);
			ParseSortType(projectRootDataItem);
			XmlReader.Read();
			while (XmlReader.NodeType != XmlNodeType.EndElement || !(XmlReader.Name == "ProjectExplorer"))
			{
				ParseProjectItem(dataManager.Root);
			}
			dataManager.Init(projectRootDataItem);
		}
	}

	private void ParseProjectItem(ProjectDataItem dataItem)
	{
		if (!XmlReader.IsStartElement("ProjectItem"))
		{
			return;
		}
		while (XmlReader.NodeType != XmlNodeType.EndElement || (!(XmlReader.Name == "ProjectItem") && !(XmlReader.Name == "ProjectRootItem")))
		{
			string attribute = XmlReader.GetAttribute("QualifiedName");
			ProjectDataItem projectDataItem = ((!IsContainerType()) ? new ProjectDataItem(new QualifiedName(attribute), dataItem.ProjectDataManager, dataItem) : new ProjectFolderDataItem(new QualifiedName(attribute), dataItem.ProjectDataManager, dataItem));
			ParseSortType(projectDataItem);
			if (!XmlReader.IsEmptyElement)
			{
				XmlReader.Read();
				ParseProjectItem(projectDataItem);
			}
			else
			{
				XmlReader.Read();
			}
		}
		XmlReader.Read();
	}

	private bool IsContainerType()
	{
		string attribute = XmlReader.GetAttribute("ContainerType");
		if (!string.IsNullOrEmpty(attribute))
		{
			return true;
		}
		return false;
	}

	private void ParseSortType(ProjectDataItem item)
	{
		string attribute = XmlReader.GetAttribute("SortType");
		if (!string.IsNullOrEmpty(attribute))
		{
			if (attribute == ContainerSortType.ByName.ToString())
			{
				item.SortType = ContainerSortType.ByName;
			}
			else if (attribute == ContainerSortType.SameAsParent.ToString())
			{
				item.SortType = ContainerSortType.SameAsParent;
			}
		}
	}
}

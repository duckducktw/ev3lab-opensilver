using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.ProjectExplorer.Modeling;

[Export(typeof(ProjectDataManagerGenerator))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class ProjectDataManagerGenerator : XmlModelGenerator
{
	public const string SchemaUri = "http://www.ni.com/ProjectData.xsd";

	internal const string ProjectRootItemElementStr = "ProjectRootItem";

	internal const string ProjectItemElementStr = "ProjectItem";

	internal const string QualifiedNameElementStr = "QualifiedName";

	internal const string ContainerTypeElementStr = "ContainerType";

	internal const string SortTypeElementStr = "SortType";

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override void Generate(Element element, PropertyContext propertyContext)
	{
		if (element is ProjectDataManager projectDataManager)
		{
			XmlWriter.WriteStartElement("ProjectExplorer", "http://www.ni.com/ProjectData.xsd");
			GenerateProjectExplorerElement(projectDataManager.ProjectManager.Root);
			XmlWriter.WriteEndElement();
		}
	}

	private void GenerateProjectExplorerElement(ProjectExplorerItem currentItem)
	{
		if (currentItem.DataItem is ProjectRootDataItem)
		{
			XmlWriter.WriteStartElement("ProjectRootItem");
		}
		else if (currentItem.DataItem != null)
		{
			XmlWriter.WriteStartElement("ProjectItem");
			XmlWriter.WriteAttributeString("QualifiedName", currentItem.QualifiedName.ToString());
			if (currentItem.DataItem is ProjectFolderDataItem)
			{
				XmlWriter.WriteAttributeString("ContainerType", "True");
			}
		}
		if (currentItem.SortType != ContainerSortType.Custom)
		{
			XmlWriter.WriteAttributeString("SortType", currentItem.SortType.ToString());
		}
		foreach (ProjectExplorerItem projectItemChild in currentItem.ProjectItemChildren)
		{
			GenerateProjectExplorerElement(projectItemChild);
		}
		XmlWriter.WriteEndElement();
	}
}

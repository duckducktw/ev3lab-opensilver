using System;
using System.ComponentModel;
using System.Xml.Serialization;
using NationalInstruments.Web.StorageServices.Project;

namespace NationalInstruments.Web.StorageServices.Restricted;

[XmlRoot(ElementName = "ProjectItemMetadata", IsNullable = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public class ProjectItemMetadataXml
{
	[XmlElement("Id")]
	public string Id { get; set; }

	[XmlElement("ModificationDate")]
	public DateTime ModificationDate { get; set; }

	internal static ProjectItemMetadataXml FromProjectItemMetadata(ProjectItemMetadata metadataXml)
	{
		if (metadataXml == null)
		{
			return null;
		}
		ProjectItemMetadataXml projectItemMetadataXml = new ProjectItemMetadataXml();
		projectItemMetadataXml.Id = metadataXml.Id;
		projectItemMetadataXml.ModificationDate = metadataXml.ModificationDate;
		return projectItemMetadataXml;
	}
}

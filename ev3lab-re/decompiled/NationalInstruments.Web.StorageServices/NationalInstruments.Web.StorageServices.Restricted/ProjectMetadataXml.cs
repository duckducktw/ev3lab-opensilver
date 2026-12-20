using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NationalInstruments.Web.StorageServices.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
[XmlRoot(ElementName = "ProjectMetadata", IsNullable = false)]
public class ProjectMetadataXml
{
	[XmlElement(IsNullable = true)]
	public string Id { get; set; }

	[XmlElement(IsNullable = true)]
	public string ProjectName { get; set; }

	[XmlElement(IsNullable = true)]
	public string OwnerId { get; set; }

	[XmlElement(IsNullable = true)]
	public DateTime? CreationDate { get; set; }

	[XmlElement(IsNullable = true)]
	public DateTime? ModificationDate { get; set; }

	[XmlElement(IsNullable = true)]
	public string RootItem { get; set; }

	public static ProjectMetadataXml FromProjectMetadata(ProjectMetadata metadataXml)
	{
		if (metadataXml == null)
		{
			return null;
		}
		ProjectMetadataXml projectMetadataXml = new ProjectMetadataXml();
		projectMetadataXml.Id = metadataXml.Id;
		projectMetadataXml.ProjectName = metadataXml.ProjectName;
		projectMetadataXml.OwnerId = metadataXml.OwnerId;
		projectMetadataXml.CreationDate = ((metadataXml.CreationDate == DateTime.MinValue) ? ((DateTime?)null) : new DateTime?(metadataXml.CreationDate));
		projectMetadataXml.ModificationDate = ((metadataXml.ModificationDate == DateTime.MinValue) ? ((DateTime?)null) : new DateTime?(metadataXml.ModificationDate));
		projectMetadataXml.RootItem = metadataXml.RootItem;
		return projectMetadataXml;
	}
}

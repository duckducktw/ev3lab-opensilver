using System;
using NationalInstruments.Web.StorageServices.Restricted;

namespace NationalInstruments.Web.StorageServices;

public class ProjectMetadata
{
	public string Id { get; internal set; }

	public string ProjectName { get; internal set; }

	public string OwnerId { get; internal set; }

	public DateTime CreationDate { get; internal set; }

	public DateTime ModificationDate { get; internal set; }

	public string RootItem { get; internal set; }

	public ProjectMetadata(string projectName, string rootItem)
		: this(null, projectName, null, DateTime.MinValue, DateTime.MinValue, rootItem)
	{
	}

	internal ProjectMetadata(string id, string projectName, string ownerId, DateTime creationDate, DateTime modificationDate, string rootItem)
	{
		Id = id;
		ProjectName = projectName;
		OwnerId = ownerId;
		CreationDate = creationDate;
		ModificationDate = modificationDate;
		RootItem = rootItem;
	}

	internal static ProjectMetadata FromProjectMetadataXml(ProjectMetadataXml metadataXml)
	{
		if (metadataXml == null)
		{
			return null;
		}
		return new ProjectMetadata(metadataXml.Id, metadataXml.ProjectName, metadataXml.OwnerId, metadataXml.CreationDate ?? DateTime.MinValue, metadataXml.ModificationDate ?? DateTime.MinValue, metadataXml.RootItem);
	}
}

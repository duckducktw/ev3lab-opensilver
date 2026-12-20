using System;
using NationalInstruments.Web.StorageServices.Restricted;

namespace NationalInstruments.Web.StorageServices.Project;

public class ProjectItemMetadata
{
	public string Id { get; internal set; }

	public DateTime ModificationDate { get; internal set; }

	internal ProjectItemMetadata(string id, DateTime modificationDate)
	{
		Id = id;
		ModificationDate = modificationDate;
	}

	internal static ProjectItemMetadata FromProjectItemMetadataXml(ProjectItemMetadataXml metadataXml)
	{
		if (metadataXml == null)
		{
			return null;
		}
		return new ProjectItemMetadata(metadataXml.Id, metadataXml.ModificationDate);
	}
}

using System.IO;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.StorageServices.Restricted;

namespace NationalInstruments.Web.StorageServices.Internal;

internal interface IProjectService
{
	void GetProjectsForCurrentUserAsync(ServiceCompletedAction<ProjectsXml> completed);

	void CreateProjectAsync(ProjectMetadataXml metadata, ServiceCompletedAction<StatusXml> completed);

	void ReadProjectAsync(string projectId, ServiceCompletedAction<ProjectMetadataXml> completed);

	void UpdateProjectAsync(string projectId, ProjectMetadataXml metadata, ServiceCompletedAction<bool> completed);

	void DeleteProjectAsync(string projectId, ServiceCompletedAction<bool> completed);

	void GetProjectItemsAsync(string projectId, ServiceCompletedAction<ProjectItemMetadataXml[]> completed);

	void PutProjectItemAsync(string projectId, string itemId, byte[] itemData, ServiceCompletedAction<bool> completed);

	void RenameProjectItemAsync(string projectId, string srcItemId, string destItemId, ServiceCompletedAction<bool> completed);

	void ReadProjectItemAsync(string projectId, string itemId, ServiceCompletedAction<Stream> completed);

	void DeleteProjectItemAsync(string projectId, string itemId, ServiceCompletedAction<bool> completed);
}

using System;
using System.ComponentModel;

namespace NationalInstruments.Web.StorageServices;

public class GetProjectsForCurrentUserCompletedEventArgs : AsyncCompletedEventArgs
{
	private ProjectMetadata[] _projects;

	public GetProjectsForCurrentUserCompletedEventArgs(ProjectMetadata[] projects, Exception error, bool canceled, object userState)
		: base(error, canceled, userState)
	{
		_projects = projects;
	}

	public ProjectMetadata[] GetProjects()
	{
		RaiseExceptionIfNecessary();
		return _projects;
	}
}

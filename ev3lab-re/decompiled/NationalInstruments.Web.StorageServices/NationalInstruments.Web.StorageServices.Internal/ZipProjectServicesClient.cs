using System;
using NationalInstruments.Web.StorageServices.Project;

namespace NationalInstruments.Web.StorageServices.Internal;

internal class ZipProjectServicesClient : ProjectServicesClient
{
	protected ZipClientArgs ZipClientArgs => ClientArgs as ZipClientArgs;

	public ZipProjectServicesClient(ClientArgs args)
		: base(args)
	{
	}

	public override void GetProjectsForCurrentUserAsync(object userState, Action<GetProjectsForCurrentUserCompletedEventArgs> callback)
	{
		throw new NotImplementedException();
	}

	public override void CreateProjectAsync(ProjectMetadata metadata, object userState, Action<CreateProjectCompletedEventArgs> callback)
	{
		throw new NotImplementedException();
	}

	public override IProjectProvider CreateProjectProvider(string projectId)
	{
		throw new NotImplementedException();
	}

	public override IReadOnlyProjectProvider CreateReadOnlyProjectProvider(string projectId)
	{
		return new ZipProjectProvider(ZipClientArgs.ZipStream);
	}
}

using NationalInstruments.Web.StorageServices;

namespace NationalInstruments.Web.Projects;

public class IsolatedStorageManager : StorageServiceStorageManager
{
	protected override int MaxPathLength => 29;

	public override ProjectServicesClient CreateProjectServicesClient()
	{
		return ProjectServicesClient.Create(ClientArgs.CreateLocal());
	}
}

using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.Web.StorageServices;

namespace NationalInstruments.Web.Projects;

public class StorageTypeData
{
	public IStorageType StorageType { get; private set; }

	public IStorageTypeInfo Metadata { get; private set; }

	public ProjectServicesClient Client { get; private set; }

	public StorageTypeData(IStorageType type, IStorageTypeInfo info, ProjectServicesClient client)
	{
		StorageType = type;
		Metadata = info;
		Client = client;
	}
}

using System.IO;
using NationalInstruments.Web.NiDotComServices;
using NationalInstruments.Web.NiDotComServices.Auth;
using NationalInstruments.Web.NiDotComServices.Endpoints;
using NationalInstruments.Web.StorageServices.Internal;

namespace NationalInstruments.Web.StorageServices;

public abstract class ClientArgs
{
	internal StorageType Type { get; set; }

	internal ClientArgs(StorageType type)
	{
		Type = type;
	}

	public static ClientArgs CreateLocal()
	{
		return new LocalClientArgs();
	}

	public static ClientArgs CreateWeb(ServiceState serviceState)
	{
		return new WebClientArgs(serviceState);
	}

	internal static ClientArgs CreateWeb(ServiceState serviceState, IEndpointService endpointService, IAuthService authService, IProjectService projectService)
	{
		return new WebClientArgs(serviceState, endpointService, authService, projectService);
	}

	public static ClientArgs CreateZip(Stream zipStream)
	{
		return new ZipClientArgs(zipStream);
	}
}

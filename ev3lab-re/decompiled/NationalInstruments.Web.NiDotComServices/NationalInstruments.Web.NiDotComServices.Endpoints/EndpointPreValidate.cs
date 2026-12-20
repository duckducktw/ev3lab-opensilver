using System;
using NationalInstruments.Web.NiDotComServices.Base;

namespace NationalInstruments.Web.NiDotComServices.Endpoints;

public class EndpointPreValidate : IServicePreValidate
{
	private string _endpointName;

	private IEndpointService _endpointService;

	private ServiceState _serviceState;

	public EndpointPreValidate(string endpointName, IEndpointService endpointService, ServiceState serviceState)
	{
		_endpointName = endpointName;
		_endpointService = endpointService;
		_serviceState = serviceState;
	}

	private void VerifyEndpoint(ValidateComplete onComplete)
	{
		if (!_serviceState.ServiceEndpoints.ContainsKey(_endpointName))
		{
			onComplete(success: false, new ServiceException("Error getting service endpoints", ErrorCode.InternalError));
		}
		else
		{
			onComplete(success: true, null);
		}
	}

	public void ValidateAsync(ValidateComplete onComplete)
	{
		if (!_serviceState.InitializedEndpoints)
		{
			_endpointService.GetEndpoints((ServiceCompletedArgs<ServicesXml> args) =>
			{
				if (args.Error == null)
				{
					bool flag = false;
					ServiceXml[] services = args.Result.Services;
					foreach (ServiceXml serviceXml in services)
					{
						if (serviceXml.Enabled)
						{
							try
							{
								_serviceState.ServiceEndpoints[serviceXml.Name] = new Uri(serviceXml.Base, UriKind.Absolute);
							}
							catch (UriFormatException)
							{
							}
						}
						else if (serviceXml.Name == _endpointName)
						{
							flag = true;
						}
					}
					_serviceState.InitializedEndpoints = true;
					if (flag)
					{
						onComplete(success: false, new ServiceException("Required service is disabled", ErrorCode.InternalError));
					}
					else
					{
						VerifyEndpoint(onComplete);
					}
				}
				else
				{
					onComplete(success: false, new ServiceException("Error getting service endpoints", ErrorCode.InternalError));
				}
			});
		}
		else
		{
			VerifyEndpoint(onComplete);
		}
	}
}

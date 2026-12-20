using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using NationalInstruments.Web.NiDotComServices.Base;

namespace NationalInstruments.Web.NiDotComServices.Endpoints;

public abstract class BaseEndpointService : IEndpointService
{
	protected abstract class BaseGetEndpointsCall : NiServiceCall<ServicesXml>
	{
		protected BaseGetEndpointsCall(ServiceState serviceState)
			: base(serviceState)
		{
		}

		protected override void DoService(ServiceCompletedAction<ServicesXml> onComplete)
		{
			IServiceRequest serviceRequest = CreateRequest();
			serviceRequest.GetResponseStreamAsync((Stream stream, Exception error) =>
			{
				ServicesXml result = NiServiceHelpers.DeserializeXmlFromStream<ServicesXml>(stream, out var error2);
				onComplete(new ServiceCompletedArgs<ServicesXml>(result, error ?? error2, cancelled: false, null));
			});
		}
	}

	private ServiceState _serviceState;

	protected ServiceState ServiceState => _serviceState;

	protected BaseEndpointService(ServiceState serviceState)
	{
		_serviceState = serviceState;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	protected abstract BaseGetEndpointsCall GetEndpointsCall();

	public void GetEndpoints(ServiceCompletedAction<ServicesXml> onComplete)
	{
		GetEndpointsCall().CallService(onComplete);
	}
}

using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;

namespace NationalInstruments.Web.NiDotComServices.Auth;

public abstract class BaseAuthService : IAuthService
{
	protected abstract class AuthServiceCall<T> : NiServiceCall<T>
	{
		protected AuthServiceCall(ServiceState serviceState, IEndpointService endpointService)
			: base(serviceState)
		{
			PreValidateHandlers.Add(new EndpointPreValidate("login", endpointService, serviceState));
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login", Justification = "TODO")]
	protected abstract class BaseLoginCall : AuthServiceCall<SessionStatusXml>
	{
		protected Credentials Credentials { get; set; }

		protected bool RememberMe { get; set; }

		protected BaseLoginCall(Credentials credentials, bool rememberMe, ServiceState serviceState, IEndpointService endpointService)
			: base(serviceState, endpointService)
		{
			Credentials = credentials;
			RememberMe = rememberMe;
		}

		protected override void DoService(ServiceCompletedAction<SessionStatusXml> onComplete)
		{
			IServiceRequest serviceRequest = CreateRequest();
			serviceRequest.GetResponseStreamAsync((Stream stream, Exception error) =>
			{
				SessionStatusXml result = NiServiceHelpers.DeserializeXmlFromStream<SessionStatusXml>(stream, out var error2);
				onComplete(new ServiceCompletedArgs<SessionStatusXml>(result, error ?? error2, cancelled: false, null));
			});
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Logout", Justification = "TODO")]
	protected abstract class BaseLogoutCall : AuthServiceCall<bool>
	{
		protected BaseLogoutCall(ServiceState serviceState, IEndpointService endpointService)
			: base(serviceState, endpointService)
		{
		}

		protected override void DoService(ServiceCompletedAction<bool> onComplete)
		{
			IServiceRequest serviceRequest = CreateRequest();
			serviceRequest.GetResponseStreamAsync((Stream stream, Exception error) =>
			{
				NiServiceHelpers.DeserializeXmlFromStream<StatusXml>(stream, out var error2);
				onComplete(new ServiceCompletedArgs<bool>(error == null && error2 == null, error ?? error2, cancelled: false, null));
			});
		}
	}

	private IEndpointService _endpointService;

	private ServiceState _serviceState;

	protected IEndpointService EndpointService => _endpointService;

	protected ServiceState ServiceState => _serviceState;

	protected BaseAuthService(ServiceState serviceState, IEndpointService endpointService)
	{
		_serviceState = serviceState;
		_endpointService = endpointService;
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login", Justification = "TODO")]
	protected abstract BaseLoginCall LoginCall(Credentials credentials, bool rememberMe);

	public void Login(Credentials credentials, bool rememberMe, ServiceCompletedAction<SessionStatusXml> onComplete)
	{
		LoginCall(credentials, rememberMe).CallService(onComplete);
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Logout", Justification = "TODO")]
	protected abstract BaseLogoutCall LogoutCall();

	public void Logout(ServiceCompletedAction<bool> onComplete)
	{
		LogoutCall().CallService(onComplete);
	}
}

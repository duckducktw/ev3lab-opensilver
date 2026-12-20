using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Threading;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;

namespace NationalInstruments.Web.NiDotComServices.Auth;

public class AuthServiceClient
{
	private IAuthService _authService;

	private ServiceState _serviceState;

	public AuthServiceClient(ServiceState serviceState)
		: this(serviceState, null, null)
	{
	}

	public AuthServiceClient(ServiceState serviceState, IAuthService authService, IEndpointService endpointService)
	{
		endpointService = endpointService ?? new HttpEndpointService(serviceState);
		_authService = authService ?? new HttpAuthService(serviceState, endpointService);
		_serviceState = serviceState;
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login", Justification = "TODO")]
	public void LoginAsync(Credentials credentials, bool rememberMe, Dispatcher dispatcher, ServiceComplete<Session> onComplete)
	{
		_authService.Login(credentials, rememberMe, (ServiceCompletedArgs<SessionStatusXml> args) =>
		{
			Session session = null;
			if (args.Error == null)
			{
				UserDetails userDetails = UserDetails.Default;
				if (args.Result.UserDetails != null)
				{
					userDetails = new UserDetails(args.Result.UserDetails.Username);
				}
				session = new Session(args.Result.AuthToken, args.Result.Secret, args.Result.RememberMeToken, userDetails);
				_serviceState.Session = session;
				if (!string.IsNullOrEmpty(args.Result.RememberMeToken))
				{
					_serviceState.Credentials = Credentials.CreateFromRememberMeToken(args.Result.RememberMeToken);
				}
				else
				{
					_serviceState.Credentials = credentials;
				}
			}
			if (onComplete != null)
			{
				if (dispatcher != null)
				{
					dispatcher.BeginInvoke((Delegate)onComplete, new object[2] { session, args.Error });
				}
				else
				{
					onComplete(session, args.Error);
				}
			}
		});
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Logout", Justification = "TODO")]
	public void LogoutAsync(Dispatcher dispatcher, ServiceComplete<bool> onComplete)
	{
		Action<bool, Exception> onLogoutComplete = (bool success, Exception error) =>
		{
			_serviceState.Session = null;
			_serviceState.Credentials = null;
			if (onComplete != null)
			{
				if (dispatcher != null)
				{
					dispatcher.BeginInvoke((Delegate)onComplete, new object[2] { success, error });
				}
				else
				{
					onComplete(success, error);
				}
			}
		};
		if (_serviceState.Session == null)
		{
			onLogoutComplete(arg1: true, null);
			return;
		}
		_authService.Logout((ServiceCompletedArgs<bool> args) =>
		{
			onLogoutComplete(args.Result, args.Error);
		});
	}
}

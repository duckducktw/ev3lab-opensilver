using System;
using NationalInstruments.Web.NiDotComServices.Base;

namespace NationalInstruments.Web.NiDotComServices.Auth;

public class AuthPreValidate : IServicePreValidate
{
	private IAuthService _authService;

	private ServiceState _serviceState;

	private bool _useCredentialProvider;

	public AuthPreValidate(IAuthService authService, ServiceState serviceState)
		: this(authService, serviceState, useCredentialProvider: true)
	{
	}

	public AuthPreValidate(IAuthService authService, ServiceState serviceState, bool useCredentialProvider)
	{
		_authService = authService;
		_serviceState = serviceState;
		_useCredentialProvider = useCredentialProvider;
	}

	public void ValidateAsync(ValidateComplete onComplete)
	{
		if (_serviceState.Session == null)
		{
			Action<bool, Exception> noCredentialsAction = (bool forceNewCredentials, Exception loginError) =>
			{
				if (_useCredentialProvider && _serviceState.CredentialProvider != null && _serviceState.CredentialProvider.CanProvideCredentials)
				{
					_serviceState.CredentialProvider.GetCredentials(forceNewCredentials, (Credentials credentials) =>
					{
						if (credentials != null)
						{
							if (_serviceState.Session != null && _serviceState.Credentials != null)
							{
								onComplete(success: true, null);
							}
							else
							{
								_authService.Login(credentials, rememberMe: false, (ServiceCompletedArgs<SessionStatusXml> reloginArgs) =>
								{
									if (reloginArgs.Error == null)
									{
										UserDetails userDetails = UserDetails.Default;
										if (reloginArgs.Result.UserDetails != null)
										{
											userDetails = new UserDetails(reloginArgs.Result.UserDetails.Username);
										}
										_serviceState.Session = new Session(reloginArgs.Result.AuthToken, reloginArgs.Result.Secret, userDetails);
										_serviceState.Credentials = credentials;
									}
									onComplete(reloginArgs.Error == null, reloginArgs.Error);
								});
							}
						}
						else
						{
							onComplete(loginError == null, loginError);
						}
					});
				}
				else
				{
					onComplete(loginError == null, loginError);
				}
			};
			if (_serviceState.Credentials == null)
			{
				noCredentialsAction(arg1: false, new ServiceException("No credentials available", ErrorCode.NotAuthenticated));
				return;
			}
			_authService.Login(_serviceState.Credentials, rememberMe: false, (ServiceCompletedArgs<SessionStatusXml> args) =>
			{
				if (args.Error == null)
				{
					UserDetails userDetails = UserDetails.Default;
					if (args.Result.UserDetails != null)
					{
						userDetails = new UserDetails(args.Result.UserDetails.Username);
					}
					_serviceState.Session = new Session(args.Result.AuthToken, args.Result.Secret, userDetails);
					onComplete(success: true, null);
				}
				else if (args.Error is ServiceException ex && (ex.ErrorCode == ErrorCode.NotAuthenticated || ex.ErrorCode == ErrorCode.NotAuthorized))
				{
					_serviceState.Credentials = null;
					noCredentialsAction(arg1: true, ex);
				}
				else
				{
					onComplete(success: false, args.Error);
				}
			});
		}
		else
		{
			onComplete(success: true, null);
		}
	}
}

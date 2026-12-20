using NationalInstruments.Web.NiDotComServices.Base;

namespace NationalInstruments.Web.NiDotComServices.Auth;

public class AuthServiceRetry<T> : AuthPreValidate, IServiceRetry<T>, IServicePreValidate
{
	private ServiceState _serviceState;

	private bool _haveRetried;

	public AuthServiceRetry(IAuthService authService, ServiceState serviceState)
		: this(authService, serviceState, true)
	{
	}

	public AuthServiceRetry(IAuthService authService, ServiceState serviceState, bool useCredentialProvider)
		: base(authService, serviceState, useCredentialProvider)
	{
		_serviceState = serviceState;
	}

	public bool ShouldRetry(ServiceCompletedArgs<T> args)
	{
		if (!_haveRetried && args.Error is ServiceException && ((ServiceException)args.Error).ErrorCode == ErrorCode.NotAuthenticated)
		{
			_serviceState.Session = null;
			_haveRetried = true;
			return true;
		}
		return false;
	}
}

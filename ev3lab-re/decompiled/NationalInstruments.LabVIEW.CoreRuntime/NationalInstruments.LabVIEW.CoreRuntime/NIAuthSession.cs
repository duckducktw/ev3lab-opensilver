using System;
using System.Linq;
using System.Net;
using System.Threading;
using NationalInstruments.LabVIEW.ExecutionFramework;
using ni.auth.client;

namespace NationalInstruments.LabVIEW.CoreRuntime;

public class NIAuthSession : INIAuthSession, INIAuthSessionOperations, IDisposable
{
	private bool _disposed;

	private NIAuthenticator _niAuthenticator;

	private AutoResetEvent _niAuthenticatorLock;

	private ManualResetEvent _waitForNiAuthenticator;

	public Uri HostUri
	{
		get
		{
			if (_niAuthenticator != null)
			{
				return _niAuthenticator.Host;
			}
			return null;
		}
	}

	public string Username
	{
		get
		{
			if (_niAuthenticator != null)
			{
				return _niAuthenticator.Username;
			}
			return null;
		}
	}

	public string SessionCookie
	{
		get
		{
			if (_niAuthenticator != null && _niAuthenticator.SessionCookie != null)
			{
				return _niAuthenticator.SessionCookie.ToString();
			}
			return null;
		}
	}

	public string[] Permissions
	{
		get
		{
			if (_niAuthenticator != null && _niAuthenticator.Permissions != null)
			{
				return _niAuthenticator.Permissions.Select((Permission p) => p.Name).ToArray();
			}
			return null;
		}
	}

	public bool IsLoggedIn
	{
		get
		{
			if (_niAuthenticator != null)
			{
				return _niAuthenticator.LoggedIn;
			}
			return false;
		}
	}

	public NIAuthSession(Uri hostUri)
	{
		CreateNIAuthenticator(hostUri);
		_niAuthenticatorLock = new AutoResetEvent(initialState: true);
		_waitForNiAuthenticator = new ManualResetEvent(initialState: false);
	}

	private void CreateNIAuthenticator(Uri hostUri)
	{
		_niAuthenticator = new NIAuthenticator(hostUri);
		_niAuthenticator.LoginCompleted += NIAuthenticator_LoginCompleted;
		_niAuthenticator.LogoutCompleted += NIAuthenticator_LogoutCompleted;
	}

	private void DisposeNIAuthenticator()
	{
		_niAuthenticator.LoginCompleted -= NIAuthenticator_LoginCompleted;
		_niAuthenticator.LogoutCompleted -= NIAuthenticator_LogoutCompleted;
		_niAuthenticator = null;
	}

	void INIAuthSessionOperations.ClearSession()
	{
		DisposeNIAuthenticator();
		_niAuthenticatorLock.Dispose();
		_niAuthenticatorLock = null;
		_waitForNiAuthenticator.Dispose();
		_waitForNiAuthenticator = null;
	}

	LoginCompletedEventArgs INIAuthSessionOperations.Login(RunContext runContext, string username, string password, bool forceRelogin)
	{
		LoginCompletedEventArgs result = null;
		if (WaitHandle.WaitAny(new WaitHandle[2] { _niAuthenticatorLock, runContext.AbortEvent }) == 0)
		{
			try
			{
				_waitForNiAuthenticator.Reset();
				if (forceRelogin)
				{
					Uri host = _niAuthenticator.Host;
					DisposeNIAuthenticator();
					CreateNIAuthenticator(host);
				}
				object[] array = new object[1];
				_niAuthenticator.Username = username;
				_niAuthenticator.Password = password;
				_niAuthenticator.LoginAsync(array);
				WaitHandle.WaitAny(new WaitHandle[2] { _waitForNiAuthenticator, runContext.AbortEvent }, 20000);
				result = array[0] as LoginCompletedEventArgs;
			}
			finally
			{
				_niAuthenticator.Password = null;
				_niAuthenticatorLock.Set();
			}
		}
		return result;
	}

	LogoutCompletedEventArgs INIAuthSessionOperations.Logout(RunContext runContext)
	{
		LogoutCompletedEventArgs result = null;
		if (WaitHandle.WaitAny(new WaitHandle[2] { _niAuthenticatorLock, runContext.AbortEvent }) == 0)
		{
			try
			{
				if (_niAuthenticator.LoggedIn)
				{
					_waitForNiAuthenticator.Reset();
					object[] array = new object[1];
					_niAuthenticator.LogoutAsync(array);
					WaitHandle.WaitAny(new WaitHandle[2] { _waitForNiAuthenticator, runContext.AbortEvent }, 20000);
					result = array[0] as LogoutCompletedEventArgs;
				}
				else
				{
					result = new LogoutCompletedEventArgs(HttpStatusCode.OK, null);
				}
			}
			finally
			{
				_niAuthenticatorLock.Set();
			}
		}
		return result;
	}

	private void NIAuthenticator_LoginCompleted(object sender, LoginCompletedEventArgs e)
	{
		if (e.UserState is object[] array)
		{
			array[0] = e;
		}
		if (_waitForNiAuthenticator != null)
		{
			_waitForNiAuthenticator.Set();
		}
	}

	private void NIAuthenticator_LogoutCompleted(object sender, LogoutCompletedEventArgs e)
	{
		if (e.UserState is object[] array)
		{
			array[0] = e;
		}
		if (_waitForNiAuthenticator != null)
		{
			_waitForNiAuthenticator.Set();
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && !_disposed)
		{
			_niAuthenticator = null;
			if (_niAuthenticatorLock != null)
			{
				_niAuthenticatorLock.Dispose();
				_niAuthenticatorLock = null;
			}
			if (_waitForNiAuthenticator != null)
			{
				_waitForNiAuthenticator.Dispose();
				_waitForNiAuthenticator = null;
			}
			_disposed = true;
		}
	}
}

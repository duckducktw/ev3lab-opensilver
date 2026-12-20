using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.SourceModel.Design;
using ni.auth.client;

namespace NationalInstruments.LabVIEW.CoreRuntime;

[Library("VI\\.Lib")]
public static class NIAuthHelpers
{
	internal static Func<Uri, INIAuthSession> SessionCreator { get; set; }

	private static void SetErrorFromLoginResult(LoginCompletedEventArgs args, Error error)
	{
		if (args == null)
		{
			error.Source = "NI Auth: Login was cancelled.";
		}
		else if (args.Code == HttpStatusCode.Forbidden || args.Code == HttpStatusCode.Unauthorized || args.Code == HttpStatusCode.BadRequest)
		{
			error.Source = "NI Auth: Invalid username or password.";
		}
		else
		{
			if (args.Error == null && args.Code == HttpStatusCode.OK)
			{
				return;
			}
			error.Source = "NI Auth: Login error." + ((args.Error != null) ? ("\n" + args.Error.ToString()) : (" (HTTP " + (int)args.Code + ")"));
		}
		error.Status = true;
		error.Code = 1;
	}

	private static bool PromptForLoginCredentials(RunContext runContext, INIAuthSession session, string username, string dialogTitle, string dialogPrompt, bool isReauth, Error error)
	{
		ManualResetEvent waitHandle = new ManualResetEvent(initialState: false);
		NIAuthLoginDialog dialog = null;
		ExecutionHelper.UIDispatcher.BeginInvoke((Action)(() =>
		{
			dialog = new NIAuthLoginDialog(runContext, session, username, dialogTitle, dialogPrompt, isReauth);
			dialog.ShowModal((DependencyObject)(object)UIHelpers.RootVisual, (BaseWindow window, object obj) =>
			{
				((ManualResetEvent)obj).Set();
			}, waitHandle);
		}));
		waitHandle.WaitOne();
		if (dialog.ShouldAbort)
		{
			runContext.Abort(new AbortVIException("User cancelled NI Auth login."));
		}
		waitHandle.Dispose();
		SetErrorFromLoginResult(dialog.LastLoginResult, error);
		return dialog.DialogOK;
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "7#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "8#", Justification = "For VIs as static methods")]
	[VirtualInstrument("Open\\ NI\\ Auth\\ Session")]
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "cancelled", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "ForVIsasstaticmethods")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "6#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "username", Justification = "TODO")]
	public static void OpenNIAuthSession([In][Parameter("server uri")] string uri, [Optional][In][Parameter("error in (no error)")] Error errorIn, [In][Parameter("username")] string username, [In][Parameter("password")] string password, [In][Parameter("dialog title")] string dialogTitle, [In][Parameter("dialog prompt")] string dialogPrompt, [Parameter("session")] out INIAuthSession session, [Parameter("error out")] out Error errorOut, [Parameter("cancelled?")] out bool cancelled)
	{
		errorOut = new Error();
		session = null;
		cancelled = false;
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		if (string.IsNullOrEmpty(uri))
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = "Open NI Auth Session: Server URI is missing. URI Example: 'http://machinename:port/'";
			return;
		}
		Uri uri2 = null;
		try
		{
			uri2 = new Uri(uri, UriKind.Absolute);
		}
		catch (UriFormatException)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = "Open NI Auth Session: Invalid server URI format. URI Example: 'http://machinename:port/'";
			return;
		}
		if (SessionCreator != null)
		{
			session = SessionCreator(uri2);
		}
		else
		{
			session = new NIAuthSession(uri2);
		}
		INIAuthSessionOperations iNIAuthSessionOperations = (INIAuthSessionOperations)session;
		try
		{
			RunContext currentRunContext = ExecutionContextManager.GetCurrentRunContext();
			if (password == null)
			{
				password = string.Empty;
			}
			if (string.IsNullOrEmpty(username))
			{
				cancelled = !PromptForLoginCredentials(currentRunContext, session, username, dialogTitle, dialogPrompt, isReauth: false, errorOut);
				return;
			}
			LoginCompletedEventArgs args = iNIAuthSessionOperations.Login(currentRunContext, username, password, forceRelogin: false);
			SetErrorFromLoginResult(args, errorOut);
		}
		catch (Exception ex2)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = ex2.Message;
		}
		finally
		{
			if (errorOut.Status)
			{
				iNIAuthSessionOperations.ClearSession();
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[VirtualInstrument("Renew\\ NI\\ Auth\\ Session")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "For VIs as static methods")]
	public static void RenewNIAuthSession([In][Parameter("session in")] INIAuthSession sessionIn, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Parameter("session out")] out INIAuthSession sessionOut, [Parameter("error out")] out Error errorOut)
	{
		errorOut = new Error();
		sessionOut = sessionIn;
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		if (sessionIn == null || !sessionIn.IsLoggedIn)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = "Renew NI Auth Session: Session not initialized.";
			return;
		}
		RunContext currentRunContext = ExecutionContextManager.GetCurrentRunContext();
		try
		{
			PromptForLoginCredentials(currentRunContext, sessionIn, sessionIn.Username, null, "Your session has expired, or you lack required permissions for the web service. Please reauthenticate.", isReauth: true, errorOut);
		}
		catch (Exception ex)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = ex.Message;
		}
	}

	[VirtualInstrument("Close\\ NI\\ Auth\\ Session")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "For VIs as static methods")]
	public static void CloseNIAuthSession([In][Parameter("session")] INIAuthSession session, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Parameter("permissions")] out string[] permissions, [Parameter("error out")] out Error errorOut)
	{
		errorOut = new Error();
		permissions = new string[0];
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		if (session == null || !session.IsLoggedIn)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = "Close NI Auth Session: Session not initialized.";
			return;
		}
		INIAuthSessionOperations iNIAuthSessionOperations = (INIAuthSessionOperations)session;
		try
		{
			LogoutCompletedEventArgs e = iNIAuthSessionOperations.Logout(ExecutionContextManager.GetCurrentRunContext());
			if (e == null)
			{
				errorOut.Status = true;
				errorOut.Code = 1;
				errorOut.Source = "Close NI Auth Session: Operation cancelled.";
			}
			else if (e.Code != HttpStatusCode.OK)
			{
				errorOut.Status = true;
				errorOut.Code = 1;
				errorOut.Source = "Close NI Auth Session: Server error on logout: HTTP " + (int)e.Code + ".";
			}
			else if (e.Error != null)
			{
				errorOut.Status = true;
				errorOut.Code = 1;
				errorOut.Source = "Close NI Auth Session: Logout error.\n" + e.Error.ToString();
			}
		}
		catch (Exception ex)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = ex.Message;
		}
		finally
		{
			if (session != null)
			{
				permissions = session.Permissions;
				iNIAuthSessionOperations.ClearSession();
			}
		}
	}

	[VirtualInstrument("Get\\ NI\\ Auth\\ Session\\ Cookie")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "For VIs as static methods")]
	public static void GetNIAuthSessionCookie([In][Parameter("session in")] INIAuthSession sessionIn, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Parameter("session out")] out INIAuthSession sessionOut, [Parameter("error out")] out Error errorOut, [Parameter("cookie")] out string cookie)
	{
		errorOut = new Error();
		sessionOut = sessionIn;
		cookie = string.Empty;
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		if (sessionIn == null)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = "Get NI Auth Session Cookie: No session specified.";
			return;
		}
		string sessionCookie = sessionIn.SessionCookie;
		if (sessionCookie == null)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = "Get NI Auth Session Cookie: Session not initialized.";
		}
		else
		{
			cookie = sessionCookie;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "username", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "For VIs as static methods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "ForVIsasstaticmethods")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "For VIs as static methods")]
	[VirtualInstrument("Get\\ NI\\ Auth\\ Session\\ Details")]
	public static void GetNIAuthSessionDetails([In][Parameter("session in")] INIAuthSession sessionIn, [Optional][In][Parameter("error in (no error)")] Error errorIn, [Parameter("session out")] out INIAuthSession sessionOut, [Parameter("error out")] out Error errorOut, [Parameter("username")] out string username, [Parameter("permissions")] out string[] permissions)
	{
		errorOut = new Error();
		sessionOut = sessionIn;
		permissions = new string[0];
		username = string.Empty;
		if ((object)errorIn != null && errorIn.Status)
		{
			errorOut = errorIn;
			return;
		}
		if (sessionIn == null)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = "Get NI Auth Session Details: No session specified.";
			return;
		}
		string[] permissions2 = sessionIn.Permissions;
		string username2 = sessionIn.Username;
		if (permissions2 == null || username2 == null)
		{
			errorOut.Status = true;
			errorOut.Code = 1;
			errorOut.Source = "Get NI Auth Session Details: Session not initialized.";
		}
		else
		{
			permissions = permissions2;
			username = username2;
		}
	}
}

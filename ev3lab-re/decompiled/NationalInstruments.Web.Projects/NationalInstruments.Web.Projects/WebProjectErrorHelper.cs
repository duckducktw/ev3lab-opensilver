using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO.IsolatedStorage;
using System.Net;
using System.Reflection;
using System.Security;
using NationalInstruments.SourceModel.ResourceManager;
using NationalInstruments.Web.NiDotComServices;

namespace NationalInstruments.Web.Projects;

[Export(typeof(WebProjectErrorHelper))]
public class WebProjectErrorHelper
{
	[Import]
	public IResourceManager ResourceManager { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public WebProjectError GetErrorMessage(Exception exception)
	{
		WebProjectError webProjectError = new WebProjectError();
		string text = "ProjSvc_";
		string text2 = null;
		_ = string.Empty;
		if (exception is ServiceException)
		{
			switch (((ServiceException)exception).ErrorCode)
			{
			case ErrorCode.CompilationFailed:
				text2 = "CompilationError";
				break;
			case ErrorCode.DeployThinClientFailed:
				text2 = "DeployFailed";
				break;
			case ErrorCode.NoBetaAccess:
				text2 = "NoBetaAccess";
				break;
			case ErrorCode.NotAuthenticated:
			case ErrorCode.NotAuthorized:
				text2 = "NotAuthorized";
				break;
			case ErrorCode.InternalError:
				text2 = "InternalError";
				break;
			}
		}
		else if (exception is WebException || exception is SecurityException)
		{
			text2 = "ConnectionError";
		}
		else if (exception is IsolatedStorageException)
		{
			text2 = "LocalStorageError";
		}
		if (text2 != null)
		{
			webProjectError.Error = ResourceManager.LoadString(Assembly.GetExecutingAssembly(), text + text2 + "_Info");
			webProjectError.Suggestions = ResourceManager.LoadString(Assembly.GetExecutingAssembly(), text + text2 + "_Suggestions");
		}
		webProjectError.Details = exception.ToString();
		return webProjectError;
	}
}

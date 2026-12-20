using System;
using System.Globalization;
using System.Windows;
using NationalInstruments.Core.Resources;

namespace NationalInstruments.Core;

public static class DebugSupport
{
	private static bool _reportedInternalError = false;

	private static ErrorReporter _errorReporter = DefaultErrorReporter;

	public static ErrorReporter Reporter
	{
		get
		{
			return _errorReporter;
		}
		set
		{
			_errorReporter = value;
		}
	}

	public static bool FailTestIfInternalErrorReported { get; set; }

	public static bool SkipDebugAssert { get; set; }

	public static bool HasReportedInternalErrorToUser => _reportedInternalError;

	public static void DefaultErrorReporter(Exception exception)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		NIMessageBox.Show(GetErrorReportHeader(exception), GetErrorReportTitle(exception), (MessageBoxButton)0);
	}

	public static string GetErrorReportTitle(Exception exception)
	{
		if (exception != null)
		{
			return NationalInstruments.Core.Resources.DebugSupport.InternalError;
		}
		return NationalInstruments.Core.Resources.DebugSupport.UnexpectedError;
	}

	public static string GetErrorReportHeader(Exception exception)
	{
		if (exception != null)
		{
			return NationalInstruments.Core.Resources.DebugSupport.AnInternalErrorOccurred;
		}
		return NationalInstruments.Core.Resources.DebugSupport.AnUnexpectedErrorOccurred;
	}

	public static string GetErrorReportDetail(Exception exception)
	{
		string text = ((exception == null) ? NationalInstruments.Core.Resources.DebugSupport.Unknown : exception.GetType().Name);
		string text2 = ((exception == null) ? NationalInstruments.Core.Resources.DebugSupport.UnexpectedError : exception.Message);
		string text3 = ((exception == null) ? string.Empty : exception.StackTrace);
		return string.Format(CultureInfo.CurrentCulture, NationalInstruments.Core.Resources.DebugSupport.ErrorMessageFormat, new object[4]
		{
			text2,
			text,
			NationalInstruments.Core.Resources.DebugSupport.ContactNationalInstruments,
			text3
		});
	}

	public static void ReportInternalErrorToUser(Exception exception)
	{
		if (!_reportedInternalError)
		{
			_reportedInternalError = true;
			if (FailTestIfInternalErrorReported)
			{
				throw new InvalidOperationException("ReportInternalErrorToUser happened during running tests", exception);
			}
			_ = SkipDebugAssert;
			if (_errorReporter == null)
			{
				_errorReporter = DefaultErrorReporter;
			}
			_errorReporter(exception);
		}
	}
}

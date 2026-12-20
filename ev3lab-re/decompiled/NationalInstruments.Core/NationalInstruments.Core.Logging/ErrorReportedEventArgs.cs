using System;
using System.Threading;

namespace NationalInstruments.Core.Logging;

public sealed class ErrorReportedEventArgs : LoggingEventArgs
{
	public Exception Exception { get; private set; }

	public override string DisplayTitle => "Error";

	public override string DisplayMessage
	{
		get
		{
			if (Exception != null)
			{
				return base.DisplayMessage + " ## Exception:" + Environment.NewLine + Exception;
			}
			return base.DisplayMessage;
		}
	}

	public ErrorReportedEventArgs(DateTime time, Thread thread, ILog source, string message, Exception exception)
		: base(time, thread, source, message)
	{
		Exception = exception;
	}
}

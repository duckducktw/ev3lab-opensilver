using System;
using System.Diagnostics;
using System.Threading;

namespace NationalInstruments.Core.Logging;

public sealed class AssertionFailedEventArgs : LoggingEventArgs
{
	public StackTrace StackTrace { get; private set; }

	public override string DisplayTitle => "Assertion Failed";

	public override string DisplayMessage
	{
		get
		{
			if (StackTrace != null)
			{
				return base.DisplayMessage + " ## Stack Trace:" + Environment.NewLine + StackTrace;
			}
			return base.DisplayMessage;
		}
	}

	public AssertionFailedEventArgs(DateTime time, Thread thread, ILog source, string message, StackTrace stackTrace)
		: base(time, thread, source, message)
	{
		StackTrace = stackTrace;
	}
}

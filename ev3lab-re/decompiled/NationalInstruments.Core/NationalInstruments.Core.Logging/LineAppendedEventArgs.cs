using System;
using System.Threading;

namespace NationalInstruments.Core.Logging;

public sealed class LineAppendedEventArgs : LoggingEventArgs
{
	public LineAppendedEventArgs(DateTime time, Thread thread, ILog source, string message)
		: base(time, thread, source, message)
	{
	}
}

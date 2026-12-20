using System;
using System.Threading;
using NationalInstruments.Restricted;

namespace NationalInstruments.Logging;

public class NILogMessage
{
	private readonly DateTimeOffset _timestamp;

	private readonly int _threadId;

	private readonly NILogMessageLevel _level;

	private readonly string _category;

	private readonly string _message;

	public DateTimeOffset TimeStamp => _timestamp;

	public int ThreadId => _threadId;

	public NILogMessageLevel Level => _level;

	public string Category => _category;

	public string Message => _message;

	public override string ToString()
	{
		return "[{0:yyyy-MM-dd HH:mm:ss.ffffff K}] {1,7}: {2} - {3}".FormatWithCurrentCulture(TimeStamp, Level, Category, Message);
	}

	internal NILogMessage(NILogMessageLevel level, string category, string message)
	{
		_timestamp = DateTimeOffset.Now;
		_threadId = Thread.CurrentThread.ManagedThreadId;
		_level = level;
		_category = category ?? "";
		_message = message ?? "";
	}
}

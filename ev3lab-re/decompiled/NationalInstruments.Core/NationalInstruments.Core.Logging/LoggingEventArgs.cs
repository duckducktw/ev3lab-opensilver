using System;
using System.Globalization;
using System.Threading;

namespace NationalInstruments.Core.Logging;

public abstract class LoggingEventArgs : EventArgs
{
	private string _stringRepresentationCached;

	private string _fullMessageCached;

	public DateTime Time { get; private set; }

	public TimeSpan TimeOffsetFromStart => Time.Subtract(Log.StartTime);

	public Thread Thread { get; private set; }

	public ILog Source { get; private set; }

	public string Message { get; private set; }

	public virtual string DisplayTitle => string.Empty;

	public virtual string DisplayMessage => Message;

	public string FullMessage
	{
		get
		{
			if (_fullMessageCached == null)
			{
				if (string.IsNullOrEmpty(DisplayTitle))
				{
					_fullMessageCached = DisplayMessage;
				}
				else
				{
					_fullMessageCached = DisplayTitle + ": " + DisplayMessage;
				}
			}
			return _fullMessageCached;
		}
	}

	protected LoggingEventArgs(DateTime time, Thread thread, ILog source, string message)
	{
		Time = time;
		Thread = thread;
		Source = source;
		Message = message;
	}

	public sealed override string ToString()
	{
		if (_stringRepresentationCached == null)
		{
			TimeSpan timeOffsetFromStart = TimeOffsetFromStart;
			string fullMessage = FullMessage;
			string text = (fullMessage.Contains("\n") ? (">>>>" + Environment.NewLine) : ">> ");
			_stringRepresentationCached = string.Format(CultureInfo.InvariantCulture, "+{0:000}.{1:000} {2} {3}{4}", new object[5]
			{
				(int)timeOffsetFromStart.TotalSeconds,
				timeOffsetFromStart.Milliseconds,
				Source.FullName,
				text,
				fullMessage
			});
		}
		return _stringRepresentationCached;
	}
}

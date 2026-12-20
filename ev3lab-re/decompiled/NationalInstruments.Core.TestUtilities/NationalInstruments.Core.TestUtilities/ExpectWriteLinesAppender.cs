using System;
using System.Collections.Generic;
using NationalInstruments.Core.Logging;
using NationalInstruments.Core.Logging.Appenders;

namespace NationalInstruments.Core.TestUtilities;

internal class ExpectWriteLinesAppender : IAppender, IDisposable
{
	private readonly int _expectedMatches;

	private readonly string _failureMessage;

	private readonly Func<LineAppendedEventArgs, bool> _filter;

	private readonly List<string> _finalRecordedFailures;

	private readonly object _syncLock = new object();

	private readonly List<LoggingEventArgs> _whiteListedEvents;

	private int _matches;

	public ExpectWriteLinesAppender(Func<LineAppendedEventArgs, bool> filter, int expectedMatches, string failureMessage, List<string> finalRecordedFailures, List<LoggingEventArgs> whiteListedEvents)
	{
		filter.VerifyArgumentIsNotNull("filter");
		failureMessage.VerifyArgumentIsNotNullOrEmpty("failureMessage");
		finalRecordedFailures.VerifyArgumentIsNotNull("finalRecordedFailures");
		whiteListedEvents.VerifyArgumentIsNotNull("whiteListedEvents");
		_filter = filter;
		_expectedMatches = expectedMatches;
		_failureMessage = failureMessage;
		_finalRecordedFailures = finalRecordedFailures;
		_whiteListedEvents = whiteListedEvents;
	}

	public void LineAppended(object sender, LineAppendedEventArgs entry)
	{
		lock (_syncLock)
		{
			if (_filter(entry))
			{
				_matches++;
				lock (_whiteListedEvents)
				{
					_whiteListedEvents.Add(entry);
					return;
				}
			}
		}
	}

	public void Dispose()
	{
		if (_expectedMatches < 0)
		{
			if (_matches <= 0)
			{
				_finalRecordedFailures.Add("ExpectWriteLines  ->  <0> events logged, expected at least one: " + _failureMessage);
			}
		}
		else if (_matches != _expectedMatches)
		{
			_finalRecordedFailures.Add($"ExpectWriteLines  ->  <{_matches}> events logged, expected <{_expectedMatches}>: {_failureMessage}");
		}
	}
}

using System;

namespace NationalInstruments.Core.Logging.Appenders;

public abstract class TextAppender : IAppender
{
	private Func<LoggingEventArgs, string> _formatterBacking;

	public Func<LoggingEventArgs, string> Formatter
	{
		get
		{
			return _formatterBacking;
		}
		set
		{
			value.VerifyArgumentIsNotNull("value");
			_formatterBacking = value;
		}
	}

	protected TextAppender()
	{
		Formatter = (LoggingEventArgs e) => e.ToString();
	}

	public abstract void LineAppended(object sender, LineAppendedEventArgs e);
}

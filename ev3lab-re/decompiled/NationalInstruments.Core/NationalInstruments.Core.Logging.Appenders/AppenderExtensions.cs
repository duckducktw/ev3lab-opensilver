using System;

namespace NationalInstruments.Core.Logging.Appenders;

public static class AppenderExtensions
{
	public static IDisposable UseAppender(this ILog log, IAppender appender)
	{
		log.VerifyArgumentIsNotNull("log");
		appender.VerifyArgumentIsNotNull("appender");
		log.LineAppended += appender.LineAppended;
		return new DisposeAction(() =>
		{
			log.LineAppended -= appender.LineAppended;
			if (appender is IDisposable disposable)
			{
				disposable.Dispose();
			}
		});
	}

	public static IDisposable TemporarilyUseAppender(this ILog log, IAppender appender)
	{
		log.VerifyArgumentIsNotNull("log");
		appender.VerifyArgumentIsNotNull("appender");
		log.LineAppended += appender.LineAppended;
		return new DisposeAction(() =>
		{
			log.LineAppended -= appender.LineAppended;
		});
	}
}

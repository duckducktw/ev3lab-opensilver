using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;

namespace NationalInstruments.Core.Logging;

public static class LogExtensions
{
	public static readonly string UnhandledExceptionErrorMessage = "An unexpected error has occurred.";

	public static readonly string AssertionFailedMessage = "<Unspecified Failure Message>";

	public static readonly string MeasurementLinePrefix = "MEASUREMENT: ";

	public static ILog AddChildLog(this ILog log, string name, bool writeLineEnabled)
	{
		log.VerifyArgumentIsNotNull("log");
		ILog log2 = log.AddChildLog(name);
		log2.WriteLineEnabled = writeLineEnabled;
		return log2;
	}

	public static ILog AddChildLogAndEnableIfDebugging(this ILog log, string name)
	{
		log.VerifyArgumentIsNotNull("log");
		ILog log2 = log.AddChildLog(name);
		log2.WriteLineEnabled = Debugger.IsAttached;
		return log2;
	}

	public static IEnumerable<ILog> GetHierarchy(this ILog log)
	{
		log.VerifyArgumentIsNotNull("log");
		for (ILog currentLog = log; currentLog != null; currentLog = currentLog.Parent)
		{
			yield return currentLog;
		}
	}

	public static void WriteLine(this ILog log)
	{
		log.VerifyArgumentIsNotNull("log");
		log.WriteLine(string.Empty);
	}

	public static void WriteLine(this ILog log, object value)
	{
		log.VerifyArgumentIsNotNull("log");
		if (log.WriteLineEnabled)
		{
			string message = ((value == null) ? "(null)" : value.ToString());
			log.WriteLine(message);
		}
	}

	public static void WriteLine(this ILog log, string format, params object[] args)
	{
		log.VerifyArgumentIsNotNull("log");
		if (log.WriteLineEnabled)
		{
			string message = string.Format(CultureInfo.InvariantCulture, format, args);
			log.WriteLine(message);
		}
	}

	public static void WriteValues(this ILog log, params object[] values)
	{
		log.VerifyArgumentIsNotNull("log");
		if (log.WriteLineEnabled)
		{
			string message = ((values == null) ? "(null)" : string.Join(" | ", values));
			log.WriteLine(message);
		}
	}

	public static void WriteProperty(this ILog log, string name, object value)
	{
		log.VerifyArgumentIsNotNull("log");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		if (log.WriteLineEnabled)
		{
			string text = ((value == null) ? "(null)" : value.ToString());
			log.WriteLine("{0} = {1}", name, text);
		}
	}

	public static void WriteListProperty<T>(this ILog log, string name, IEnumerable<T> list)
	{
		log.VerifyArgumentIsNotNull("log");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		if (log.WriteLineEnabled)
		{
			string text = ((list == null) ? "(null)" : string.Join(", ", list));
			log.WriteProperty(name, "[" + text + "]");
		}
	}

	public static IDisposable TrackEnterAndExit(this ILog log, string name)
	{
		log.VerifyArgumentIsNotNull("log");
		if (log.WriteLineEnabled)
		{
			log.WriteLine("Entering: " + name);
			return new DisposeAction(() =>
			{
				log.WriteLine("Exiting: " + name);
			});
		}
		return DisposeAction.DisabledInstance;
	}

	public static void PrettyPrintSuperSlow(this ILog log, object value)
	{
		log.PrettyPrintSuperSlow(value, singleLine: false, 1, includePrivateMembers: false);
	}

	public static void PrettyPrintSuperSlow(this ILog log, object value, bool singleLine, int recursiveDepth, bool includePrivateMembers)
	{
		log.VerifyArgumentIsNotNull("log");
		if (recursiveDepth < 0)
		{
			throw new ArgumentOutOfRangeException("recursiveDepth");
		}
		if (log.WriteLineEnabled)
		{
			log.WriteLine(PrettyPrinter.PrettyPrint(value, singleLine, recursiveDepth, includePrivateMembers));
		}
	}

	public static void PrettyPrintSuperSlow(this ILog log, string name, object value)
	{
		log.PrettyPrintSuperSlow(name, value, singleLine: false, 1, includePrivateMembers: false);
	}

	public static void PrettyPrintSuperSlow(this ILog log, string name, object value, bool singleLine, int recursiveDepth, bool includePrivateMembers)
	{
		log.VerifyArgumentIsNotNull("log");
		name.VerifyArgumentIsNotNullOrEmpty(name);
		if (recursiveDepth < 0)
		{
			throw new ArgumentOutOfRangeException("recursiveDepth");
		}
		if (log.WriteLineEnabled)
		{
			log.WriteProperty(name, PrettyPrinter.PrettyPrint(value, singleLine, recursiveDepth, includePrivateMembers));
		}
	}

	public static void ReportError(this ILog log, Exception exception)
	{
		log.VerifyArgumentIsNotNull("log");
		log.ReportError(exception, UnhandledExceptionErrorMessage);
	}

	public static void ReportError(this ILog log, string message)
	{
		log.VerifyArgumentIsNotNull("log");
		log.ReportError(null, message);
	}

	public static void Assert(this ILog log, bool condition)
	{
		log.VerifyArgumentIsNotNull("log");
		log.Assert(condition, AssertionFailedMessage);
	}

	public static void AssertFail(this ILog log)
	{
		log.VerifyArgumentIsNotNull("log");
		log.Assert(condition: false, AssertionFailedMessage);
	}

	public static void AssertFail(this ILog log, string message)
	{
		log.VerifyArgumentIsNotNull("log");
		log.Assert(condition: false, message);
	}

	public static void WriteMeasurement(this ILog log, string name, object value)
	{
		log.VerifyArgumentIsNotNull("log");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		log.WriteLine("{0}{1}: {2}", MeasurementLinePrefix, name, value);
	}

	public static void WriteMeasurement(this ILog log, string name, object value, string units)
	{
		log.VerifyArgumentIsNotNull("log");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		units.VerifyArgumentIsNotNullOrEmpty("units");
		log.WriteLine("{0}{1}: {2} {3}", MeasurementLinePrefix, name, value, units);
	}

	public static void WriteMeasurements(this ILog log, string name, IEnumerable values)
	{
		log.WriteMeasurement(name, GetValuesAsMeasurement(values, null));
	}

	public static void WriteMeasurements(this ILog log, string name, IEnumerable values, string units)
	{
		units.VerifyArgumentIsNotNullOrEmpty("units");
		log.WriteMeasurement(name, GetValuesAsMeasurement(values, units));
	}

	private static string GetValuesAsMeasurement(IEnumerable values, string units)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		foreach (object value in values)
		{
			if (flag)
			{
				stringBuilder.Append(", ");
			}
			else
			{
				flag = true;
			}
			stringBuilder.Append(value);
			if (units != null)
			{
				stringBuilder.Append(" ");
				stringBuilder.Append(units);
			}
		}
		return stringBuilder.ToString();
	}

	public static LapTimer MeasureLapTimes(this ILog log, string name)
	{
		log.VerifyArgumentIsNotNull("log");
		if (log.WriteLineEnabled)
		{
			return new LapTimer((LapTimer timer) =>
			{
				ReadOnlyCollection<TimeSpan> lapTimes = timer.LapTimes;
				if (!lapTimes.Any())
				{
					throw new InvalidOperationException("The lap timer has nothing to output.");
				}
				log.WriteMeasurements(name, lapTimes.Select((TimeSpan lap) => lap.TotalMilliseconds), "ms");
			});
		}
		return LapTimer.DisabledInstance;
	}

	public static Timer MeasureTime(this ILog log, string name)
	{
		log.VerifyArgumentIsNotNull("log");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		if (log.WriteLineEnabled)
		{
			return new Timer((Timer timer) =>
			{
				log.WriteMeasurement(name, timer.Time, "ms");
			});
		}
		return Timer.DisabledInstance;
	}

	public static IDisposable MeasureMemoryUsageDelta(this ILog log, string name)
	{
		log.VerifyArgumentIsNotNull("log");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		if (log.WriteLineEnabled)
		{
			long startMemory = 0L;
			IDisposable result = new DisposeAction(() =>
			{
				GC.Collect();
				GC.WaitForPendingFinalizers();
				long totalMemory = GC.GetTotalMemory(forceFullCollection: true);
				long num = totalMemory - startMemory;
				log.WriteMeasurement(name, num.ToString("+#,#;-#,#;0", CultureInfo.InvariantCulture), "bytes");
			});
			GC.Collect();
			GC.WaitForPendingFinalizers();
			startMemory = GC.GetTotalMemory(forceFullCollection: true);
			return result;
		}
		return DisposeAction.DisabledInstance;
	}

	public static IDisposable UseAppender(this ILog log, EventHandler<LineAppendedEventArgs> appender)
	{
		log.VerifyArgumentIsNotNull("log");
		appender.VerifyArgumentIsNotNull("appender");
		log.LineAppended += appender;
		return new DisposeAction(() =>
		{
			log.LineAppended -= appender;
		});
	}
}

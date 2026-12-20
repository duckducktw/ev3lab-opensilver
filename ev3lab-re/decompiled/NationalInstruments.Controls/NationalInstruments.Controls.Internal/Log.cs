using System;
using System.Globalization;
using NationalInstruments.Logging;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal class Log
{
	public static bool IsVerboseEnabled => NILog.IsLevelEnabled(NILogMessageLevel.Verbose);

	public static bool IsInfoEnabled => NILog.IsLevelEnabled(NILogMessageLevel.Info);

	public static bool IsWarningEnabled => NILog.IsLevelEnabled(NILogMessageLevel.Warning);

	public static bool IsErrorEnabled => NILog.IsLevelEnabled(NILogMessageLevel.Error);

	public static void Error(Exception exception)
	{
		if (IsErrorEnabled)
		{
			string fullName = exception.GetType().FullName;
			Message(NILogMessageLevel.Error, fullName, exception.ToString());
		}
	}

	public static void Error(string category, Exception exception)
	{
		if (IsErrorEnabled)
		{
			Message(NILogMessageLevel.Error, category, exception.ToString());
		}
	}

	public static void Verbose(string category, string message)
	{
		Message(NILogMessageLevel.Verbose, category, message);
	}

	public static void Verbose(string category, string format, object arg1)
	{
		Message(NILogMessageLevel.Verbose, category, format, arg1);
	}

	public static void Verbose(string category, string format, object arg1, object arg2)
	{
		Message(NILogMessageLevel.Verbose, category, format, arg1, arg2);
	}

	public static void Verbose(string category, string format, object arg1, object arg2, object arg3)
	{
		Message(NILogMessageLevel.Verbose, category, format, arg1, arg2, arg3);
	}

	public static void Verbose(string category, string format, params object[] args)
	{
		Message(NILogMessageLevel.Verbose, category, format, args);
	}

	public static void Info(string category, string message)
	{
		Message(NILogMessageLevel.Info, category, message);
	}

	public static void Info(string category, string format, object arg1)
	{
		Message(NILogMessageLevel.Info, category, format, arg1);
	}

	public static void Info(string category, string format, object arg1, object arg2)
	{
		Message(NILogMessageLevel.Info, category, format, arg1, arg2);
	}

	public static void Info(string category, string format, object arg1, object arg2, object arg3)
	{
		Message(NILogMessageLevel.Info, category, format, arg1, arg2, arg3);
	}

	public static void Info(string category, string format, params object[] args)
	{
		Message(NILogMessageLevel.Info, category, format, args);
	}

	public static void Warning(string category, string message)
	{
		Message(NILogMessageLevel.Warning, category, message);
	}

	public static void Warning(string category, string format, object arg1)
	{
		Message(NILogMessageLevel.Warning, category, format, arg1);
	}

	public static void Warning(string category, string format, object arg1, object arg2)
	{
		Message(NILogMessageLevel.Warning, category, format, arg1, arg2);
	}

	public static void Warning(string category, string format, object arg1, object arg2, object arg3)
	{
		Message(NILogMessageLevel.Warning, category, format, arg1, arg2, arg3);
	}

	public static void Warning(string category, string format, params object[] args)
	{
		Message(NILogMessageLevel.Warning, category, format, args);
	}

	public static void Message(NILogMessageLevel level, string category, string message)
	{
		if (NILog.IsLevelEnabled(level))
		{
			NILog.Message(level, category, message);
		}
	}

	public static void Message(NILogMessageLevel level, string category, string format, object arg1)
	{
		if (NILog.IsLevelEnabled(level))
		{
			string message = string.Format(CultureInfo.InvariantCulture, format ?? "<null>", new object[1] { arg1 ?? "<null>" });
			NILog.Message(level, category, message);
		}
	}

	public static void Message(NILogMessageLevel level, string category, string format, object arg1, object arg2)
	{
		if (NILog.IsLevelEnabled(level))
		{
			string message = string.Format(CultureInfo.InvariantCulture, format ?? "<null>", new object[2]
			{
				arg1 ?? "<null>",
				arg2 ?? "<null>"
			});
			NILog.Message(level, category, message);
		}
	}

	public static void Message(NILogMessageLevel level, string category, string format, object arg1, object arg2, object arg3)
	{
		if (NILog.IsLevelEnabled(level))
		{
			string message = string.Format(CultureInfo.InvariantCulture, format ?? "<null>", new object[3]
			{
				arg1 ?? "<null>",
				arg2 ?? "<null>",
				arg3 ?? "<null>"
			});
			NILog.Message(level, category, message);
		}
	}

	public static void Message(NILogMessageLevel level, string category, string format, params object[] args)
	{
		if (!NILog.IsLevelEnabled(level))
		{
			return;
		}
		for (int i = 0; i < args.Length; i++)
		{
			if (args[i] == null)
			{
				args[i] = "<null>";
			}
		}
		string message = string.Format(CultureInfo.InvariantCulture, format, args);
		NILog.Message(level, category, message);
	}
}

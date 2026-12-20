using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using NationalInstruments.Logging;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class NILog
{
	private sealed class LoggerRegistration : ILoggerRegistration, IDisposable
	{
		private readonly NILoggerBase _logger;

		private LogDispatcher _dispatcher;

		public bool IsRegistered => _dispatcher != null;

		public NILoggerBase Logger => _logger;

		public NILogMessageLevel MinimumLevel { get; set; }

		public LoggerRegistration(LogDispatcher dispatcher, NILoggerBase logger, NILogMessageLevel minimumLevel)
		{
			_logger = logger;
			_dispatcher = dispatcher;
			MinimumLevel = minimumLevel;
		}

		public void Dispose()
		{
			LogDispatcher value = null;
			LogDispatcher dispatcher = _dispatcher;
			Interlocked.CompareExchange(ref _dispatcher, value, dispatcher)?.UnregisterLogger(this);
		}

		public override string ToString()
		{
			return "Registration: Logger={0}, MinimumLevel={1}".FormatWithCurrentCulture(Logger, MinimumLevel);
		}
	}

	private sealed class LogDispatcher
	{
		private static readonly object _registrationsLock = new object();

		private static LogDispatcher _instance;

		private readonly BlockingCollection<NILogMessage> _messages = new BlockingCollection<NILogMessage>(100);

		private readonly Dictionary<int, LoggerRegistration> _registrations = new Dictionary<int, LoggerRegistration>();

		private NILogMessageLevel _minimumLevel = NILogMessageLevel.Error;

		private int _lastRegistrationKey;

		private Thread _workerThread;

		public static LogDispatcher Instance => Interlocked.CompareExchange(ref _instance, null, null);

		public NILogMessageLevel MinimumLevel => _minimumLevel;

		private LogDispatcher()
		{
		}

		public static ILoggerRegistration RegisterLogger(NILoggerBase logger, NILogMessageLevel loggerMinimumLevel)
		{
			LoggerRegistration loggerRegistration;
			NILogMessageLevel? nILogMessageLevel;
			lock (_registrationsLock)
			{
				LogDispatcher instance = _instance;
				if (instance == null)
				{
					LogDispatcher value = new LogDispatcher();
					LogDispatcher comparand = null;
					Interlocked.CompareExchange(ref _instance, value, comparand);
					instance = _instance;
				}
				int? registrationKey = logger.RegistrationKey;
				if (registrationKey.HasValue)
				{
					loggerRegistration = instance._registrations[registrationKey.Value];
					nILogMessageLevel = loggerRegistration.MinimumLevel;
					loggerRegistration.MinimumLevel = loggerMinimumLevel;
					if (instance._minimumLevel == nILogMessageLevel)
					{
						instance._minimumLevel = instance.GetMinimumLoggingLevel();
					}
				}
				else
				{
					loggerRegistration = new LoggerRegistration(instance, logger, loggerMinimumLevel);
					nILogMessageLevel = null;
					int unusedRegistrationKey = instance.GetUnusedRegistrationKey();
					instance._registrations.Add(unusedRegistrationKey, loggerRegistration);
					logger.RegistrationKey = unusedRegistrationKey;
					if (loggerMinimumLevel < instance._minimumLevel)
					{
						instance._minimumLevel = loggerMinimumLevel;
					}
				}
			}
			if (loggerMinimumLevel != nILogMessageLevel)
			{
				if (nILogMessageLevel.HasValue)
				{
					logger.OnUnregister(nILogMessageLevel.Value);
				}
				logger.OnRegister(loggerMinimumLevel);
			}
			return loggerRegistration;
		}

		public void UnregisterLogger(LoggerRegistration registration)
		{
			NILoggerBase logger = registration.Logger;
			lock (_registrationsLock)
			{
				int value = logger.RegistrationKey.Value;
				logger.RegistrationKey = null;
				_registrations.Remove(value);
				if (_registrations.Count == 0)
				{
					_instance = null;
					_messages.CompleteAdding();
				}
				else if (registration.MinimumLevel == _minimumLevel)
				{
					_minimumLevel = GetMinimumLoggingLevel();
				}
			}
			logger.OnUnregister(registration.MinimumLevel);
		}

		public void QueueMessage(NILogMessage logMessage)
		{
			if (_messages.IsAddingCompleted)
			{
				return;
			}
			try
			{
				_messages.TryAdd(logMessage);
				if (_workerThread == null)
				{
					Thread thread = new Thread(DispatchMessages);
					thread.Name = "NI Log Message dispatcher";
					thread.IsBackground = true;
					Thread thread2 = thread;
					Thread value = thread2;
					Thread comparand = null;
					Thread thread3 = Interlocked.CompareExchange(ref _workerThread, value, comparand);
					if (thread3 == null)
					{
						_workerThread.Start();
					}
				}
			}
			catch (InvalidOperationException)
			{
			}
		}

		private void DispatchMessages()
		{
			int num = _lastRegistrationKey - 1;
			LoggerRegistration[] array = null;
			foreach (NILogMessage item in _messages.GetConsumingEnumerable())
			{
				if (num != _lastRegistrationKey)
				{
					lock (_registrationsLock)
					{
						array = _registrations.Values.ToArray();
						num = _lastRegistrationKey;
					}
				}
				LoggerRegistration[] array2 = array;
				foreach (LoggerRegistration loggerRegistration in array2)
				{
					if (item.Level >= loggerRegistration.MinimumLevel)
					{
						loggerRegistration.Logger.Log(item);
					}
				}
			}
		}

		private int GetUnusedRegistrationKey()
		{
			while (_registrations.ContainsKey(_lastRegistrationKey))
			{
				_lastRegistrationKey++;
			}
			return _lastRegistrationKey;
		}

		private NILogMessageLevel GetMinimumLoggingLevel()
		{
			return _registrations.Values.Select((LoggerRegistration r) => r.MinimumLevel).Aggregate((NILogMessageLevel left, NILogMessageLevel right) => (left >= right) ? right : left);
		}
	}

	internal const int MaximumUnprocessedMessages = 100;

	public static bool IsLevelEnabled(NILogMessageLevel level)
	{
		LogDispatcher instance = LogDispatcher.Instance;
		if (instance != null)
		{
			return instance.MinimumLevel <= level;
		}
		return false;
	}

	internal static ILoggerRegistration RegisterLogger(NILoggerBase logger, NILogMessageLevel minimumLevel)
	{
		logger.GuardParam("logger").NotNull();
		minimumLevel.GuardParam("minimumLevel").EnumIsDefined();
		return LogDispatcher.RegisterLogger(logger, minimumLevel);
	}

	private static void QueueMessage(NILogMessageLevel level, string category, string message)
	{
		LogDispatcher instance = LogDispatcher.Instance;
		if (instance != null)
		{
			NILogMessage logMessage = new NILogMessage(level, category, message);
			instance.QueueMessage(logMessage);
		}
	}

	public static void Message(NILogMessageLevel level, string category, string message)
	{
		if (IsLevelEnabled(level))
		{
			QueueMessage(level, category, message);
		}
	}

	public static void Message(NILogMessageLevel level, string category, string format, object arg1)
	{
		if (IsLevelEnabled(level))
		{
			string message = string.Format(CultureInfo.InvariantCulture, format ?? "<null>", new object[1] { arg1 ?? "<null>" });
			QueueMessage(level, category, message);
		}
	}

	public static void Message(NILogMessageLevel level, string category, string format, object arg1, object arg2)
	{
		if (IsLevelEnabled(level))
		{
			string message = string.Format(CultureInfo.InvariantCulture, format ?? "<null>", new object[2]
			{
				arg1 ?? "<null>",
				arg2 ?? "<null>"
			});
			QueueMessage(level, category, message);
		}
	}

	public static void Message(NILogMessageLevel level, string category, string format, object arg1, object arg2, object arg3)
	{
		if (IsLevelEnabled(level))
		{
			string message = string.Format(CultureInfo.InvariantCulture, format ?? "<null>", new object[3]
			{
				arg1 ?? "<null>",
				arg2 ?? "<null>",
				arg3 ?? "<null>"
			});
			QueueMessage(level, category, message);
		}
	}

	public static void Message(NILogMessageLevel level, string category, string format, params object[] args)
	{
		if (!IsLevelEnabled(level))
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
		QueueMessage(level, category, message);
	}
}

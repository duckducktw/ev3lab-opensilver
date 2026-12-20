using System;
using NationalInstruments.Restricted;

namespace NationalInstruments.Logging;

public abstract class NILoggerBase
{
	private readonly Func<string, bool> _categoryFilter;

	private int? _registrationKey;

	public Func<string, bool> CategoryFilter => _categoryFilter;

	internal int? RegistrationKey
	{
		get
		{
			return _registrationKey;
		}
		set
		{
			_registrationKey = value;
		}
	}

	protected NILoggerBase(Func<string, bool> categoryFilter)
	{
		_categoryFilter = categoryFilter;
	}

	protected NILoggerBase()
		: this(null)
	{
	}

	public static ILoggerRegistration Register(NILoggerBase logger, NILogMessageLevel minimumLevel)
	{
		return NILog.RegisterLogger(logger, minimumLevel);
	}

	protected abstract void LogCore(NILogMessage message);

	protected internal virtual void OnRegister(NILogMessageLevel minimumLevel)
	{
	}

	protected internal virtual void OnUnregister(NILogMessageLevel minimumLevel)
	{
	}

	internal void Log(NILogMessage message)
	{
		if (_categoryFilter == null || _categoryFilter(message.Category))
		{
			LogCore(message);
		}
	}
}

using System;

namespace NationalInstruments.Logging;

public interface ILoggerRegistration : IDisposable
{
	bool IsRegistered { get; }

	NILoggerBase Logger { get; }

	NILogMessageLevel MinimumLevel { get; }
}

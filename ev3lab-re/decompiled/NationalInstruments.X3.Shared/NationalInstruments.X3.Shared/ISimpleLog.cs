using System;

namespace NationalInstruments.X3.Shared;

public interface ISimpleLog : IDisposable
{
	void WriteLine(string message);

	void WriteLine(string format, params object[] args);

	void Assert(bool condition, string message);

	void ReportError(Exception exception, string message);

	void ReportOnNextLaunch();
}

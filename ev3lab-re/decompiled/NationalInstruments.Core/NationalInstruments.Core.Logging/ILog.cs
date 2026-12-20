using System;
using System.Collections.ObjectModel;

namespace NationalInstruments.Core.Logging;

public interface ILog
{
	string FullName { get; }

	string Name { get; }

	ILog Parent { get; }

	ReadOnlyCollection<ILog> Children { get; }

	bool WriteLineEnabled { get; set; }

	event EventHandler<LineAppendedEventArgs> LineAppended;

	event EventHandler<AssertionFailedEventArgs> AssertionFailed;

	event EventHandler<ErrorReportedEventArgs> ErrorReported;

	ILog AddChildLog(string name);

	ILog AddChildLog(ILog log);

	void WriteLine(string message);

	void Assert(bool condition, string message);

	void ReportError(Exception exception, string message);
}

using System;

namespace NationalInstruments;

public interface IDebugHost
{
	void LogMessage(string message);

	void DisplayDebugAssert(string message, Action<DebugAssertResult> displayComplete);
}

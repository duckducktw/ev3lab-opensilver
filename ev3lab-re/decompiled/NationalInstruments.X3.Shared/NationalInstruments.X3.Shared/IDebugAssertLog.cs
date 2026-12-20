namespace NationalInstruments.X3.Shared;

public interface IDebugAssertLog
{
	void DebugLogAssert(bool assertion, string message);
}

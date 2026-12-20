namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public class AsyncExecutionHighlightCountersChangedEventArgs : VIDebugEventArgs
{
	public AsyncExecutionHighlightCountersChangedEventArgs(IDebugTarget debugTarget, IDebugVI debugVI)
		: base(debugTarget, debugVI)
	{
	}
}

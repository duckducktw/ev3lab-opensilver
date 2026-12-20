namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public abstract class VIDebugStateChangedEventArgs : VIDebugEventArgs
{
	public virtual VIDebugState OldVIDebugState { get; private set; }

	public virtual VIDebugState NewVIDebugState { get; private set; }

	protected VIDebugStateChangedEventArgs(IDebugTarget debugTarget, IDebugVI debugVI, VIDebugState oldVIDebugState, VIDebugState newVIDebugState)
		: base(debugTarget, debugVI)
	{
		OldVIDebugState = oldVIDebugState;
		NewVIDebugState = newVIDebugState;
	}
}

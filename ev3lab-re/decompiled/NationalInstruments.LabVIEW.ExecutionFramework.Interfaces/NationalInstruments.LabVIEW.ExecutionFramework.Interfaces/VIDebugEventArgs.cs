namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public abstract class VIDebugEventArgs : DebugEventArgs
{
	public virtual IDebugVI DebugVI { get; private set; }

	protected VIDebugEventArgs(IDebugTarget target, IDebugVI debugVI)
		: base(target)
	{
		DebugVI = debugVI;
	}
}

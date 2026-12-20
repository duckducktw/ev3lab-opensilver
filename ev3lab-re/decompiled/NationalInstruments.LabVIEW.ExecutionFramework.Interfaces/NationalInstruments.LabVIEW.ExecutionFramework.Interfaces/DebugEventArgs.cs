using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public abstract class DebugEventArgs : EventArgs
{
	public virtual IDebugTarget DebugTarget { get; private set; }

	protected DebugEventArgs(IDebugTarget debugTarget)
	{
		DebugTarget = debugTarget;
	}
}

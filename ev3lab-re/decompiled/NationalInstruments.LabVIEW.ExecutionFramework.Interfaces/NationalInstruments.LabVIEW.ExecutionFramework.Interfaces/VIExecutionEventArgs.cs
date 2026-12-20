namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public abstract class VIExecutionEventArgs : ExecutionEventArgs
{
	public virtual IExecutionVI ExecutionVI { get; private set; }

	protected VIExecutionEventArgs(IExecutionTarget target, IExecutionVI executionVI)
		: base(target)
	{
		ExecutionVI = executionVI;
	}
}

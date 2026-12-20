using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public abstract class VIExecutionStateChangedEventArg : VIExecutionEventArgs
{
	public virtual VIExecutionState OldVIExecutionState { get; private set; }

	public virtual VIExecutionState NewVIExecutionState { get; private set; }

	protected VIExecutionStateChangedEventArg(IExecutionTarget target, IExecutionVI executionVI, VIExecutionState oldState, VIExecutionState newState)
		: base(target, executionVI)
	{
		OldVIExecutionState = oldState;
		NewVIExecutionState = newState;
	}
}

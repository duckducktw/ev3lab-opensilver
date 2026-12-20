using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

internal class ExecutionStateChangedEventArg : VIExecutionStateChangedEventArg
{
	public ExecutionStateChangedEventArg(IExecutionTarget target, IExecutionVI executionVI, VIExecutionState oldState, VIExecutionState newState)
		: base(target, executionVI, oldState, newState)
	{
	}
}

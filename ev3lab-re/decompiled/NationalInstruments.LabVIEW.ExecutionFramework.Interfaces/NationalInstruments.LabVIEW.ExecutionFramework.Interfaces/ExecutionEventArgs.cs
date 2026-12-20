using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public abstract class ExecutionEventArgs : EventArgs
{
	public virtual IExecutionTarget ExecutionTarget { get; private set; }

	protected ExecutionEventArgs(IExecutionTarget executionTarget)
	{
		ExecutionTarget = executionTarget;
	}
}

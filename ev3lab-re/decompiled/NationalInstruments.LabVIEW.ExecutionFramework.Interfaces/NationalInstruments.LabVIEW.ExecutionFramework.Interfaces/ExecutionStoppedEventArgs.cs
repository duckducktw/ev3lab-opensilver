using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public class ExecutionStoppedEventArgs : EventArgs
{
	public IExecutionVI ExecutionVI { get; private set; }

	public ExecutionStoppedEventArgs(IExecutionVI executionVI)
	{
		ExecutionVI = executionVI;
	}
}

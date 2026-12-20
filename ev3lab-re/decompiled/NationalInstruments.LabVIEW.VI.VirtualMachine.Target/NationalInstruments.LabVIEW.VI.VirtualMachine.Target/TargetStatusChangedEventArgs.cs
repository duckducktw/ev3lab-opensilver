using System;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public class TargetStatusChangedEventArgs : EventArgs
{
	public string TargetSerialNumber { get; set; }

	public string ModuleName { get; set; }

	public VIExecutionState State { get; set; }
}

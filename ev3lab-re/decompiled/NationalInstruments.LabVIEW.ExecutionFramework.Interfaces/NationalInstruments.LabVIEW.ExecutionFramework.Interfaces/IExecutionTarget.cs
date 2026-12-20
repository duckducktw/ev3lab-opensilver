using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public interface IExecutionTarget : IDisposable
{
	event EventHandler<VIActivationEventArg> VIActivationEvent;

	IExecutionVI GetVI(IDeployedPackage deployedPackage);

	IExecutionVI GetVI(IDeployedPackage deployedPackage, string viName);

	void SetVI(IExecutionVI executionVI);
}

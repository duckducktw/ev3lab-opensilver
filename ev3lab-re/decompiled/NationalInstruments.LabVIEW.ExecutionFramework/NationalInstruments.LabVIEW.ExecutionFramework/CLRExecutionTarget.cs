using System;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public sealed class CLRExecutionTarget : IExecutionTarget, IDisposable
{
	public event EventHandler<VIActivationEventArg> VIActivationEvent
	{
		add
		{
			TheCLRRuntime.VIActivationEventHandler = (EventHandler<VIActivationEventArg>)Delegate.Combine(TheCLRRuntime.VIActivationEventHandler, value);
		}
		remove
		{
			TheCLRRuntime.VIActivationEventHandler = (EventHandler<VIActivationEventArg>)Delegate.Remove(TheCLRRuntime.VIActivationEventHandler, value);
		}
	}

	public IExecutionVI GetVI(IDeployedPackage deployedPackage)
	{
		if (deployedPackage is CLRDeployedPackage cLRDeployedPackage)
		{
			return new VICaller(cLRDeployedPackage.VIInfo, cLRDeployedPackage.GeneratedAssembly);
		}
		throw new NotImplementedException("Unknown deployed package.");
	}

	public IExecutionVI GetVI(IDeployedPackage deployedPackage, string viName)
	{
		if (deployedPackage is CLRDeployedPackage cLRDeployedPackage)
		{
			VIInfo viInfo = new VIInfo(cLRDeployedPackage.VIInfo.TypeName, viName);
			return new VICaller(viInfo, cLRDeployedPackage.GeneratedAssembly);
		}
		throw new NotImplementedException("Unknown deployed package.");
	}

	public void SetVI(IExecutionVI executionVI)
	{
		throw new NotImplementedException();
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool isDisposing)
	{
	}
}

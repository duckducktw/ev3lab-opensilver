using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public sealed class DeployExecutionAndDebugTarget : IDeployTarget, IExecutionTarget, IDisposable, IDebugTarget, IPartImportsSatisfiedNotification
{
	private ExecutionAndDebugVI _currentVI;

	[Import]
	public ITargetCommunication TargetLink { get; set; }

	public event EventHandler<VIActivationEventArg> VIActivationEvent;

	public void OnImportsSatisfied()
	{
		TargetLink.OnTargetStatusChanged += TargetLink_OnTargetStatusChanged;
	}

	private void TargetLink_OnTargetStatusChanged(object sender, TargetStatusChangedEventArgs e)
	{
		if (_currentVI != null && e.State == VIExecutionState.viIdle)
		{
			_currentVI.IsRunning = false;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public IDeployedPackage Deploy(IBuiltPackage package)
	{
		return new DeployedPackage(package as BuiltPackage);
	}

	public void Store(IBuiltPackage package, Stream stream)
	{
		throw new NotImplementedException();
	}

	public IDeployedPackage DeployFrom(Stream stream)
	{
		throw new NotImplementedException();
	}

	public IExecutionVI GetVI(IDeployedPackage deployedPackage)
	{
		throw new NotImplementedException("Unknown deployed package.");
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public IExecutionVI GetVI(IDeployedPackage iDeployedPackage, string viName)
	{
		DeployedPackage deployedPackage = iDeployedPackage as DeployedPackage;
		IExecutionVI executionVI = deployedPackage.GetExecutionVI(viName, this);
		if (executionVI != null)
		{
			SetVI(executionVI);
		}
		return executionVI;
	}

	public void SetVI(IExecutionVI executionVI)
	{
		if (_currentVI != null && _currentVI != executionVI)
		{
			_currentVI.IsRunning = false;
		}
		_currentVI = (ExecutionAndDebugVI)executionVI;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
	public void InvokeViActivationEvent(VIActivationEventArg e)
	{
		VIActivationEvent?.Invoke(this, e);
	}

	public IDebugVI GetDebugVI(IDeployedPackage deployedPackage)
	{
		throw new NotImplementedException();
	}

	public IDebugVI GetDebugVI(IExecutionVI vi)
	{
		throw new NotImplementedException();
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "isDisposing", Justification = "TODO")]
	private void Dispose(bool isDisposing)
	{
	}
}

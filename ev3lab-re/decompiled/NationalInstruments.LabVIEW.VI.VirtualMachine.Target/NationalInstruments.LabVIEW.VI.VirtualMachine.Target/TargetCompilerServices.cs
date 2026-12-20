using System;
using System.ComponentModel.Composition;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.Compiler;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

[ExportProjectService("NationalInstruments.LabVIEW.Compiler.ITargetCompilerServices")]
[BindsToModelDefinitionType("VIVMTarget")]
public class TargetCompilerServices : ProjectService, ITargetCompilerServices, IDisposable
{
	private DeployExecutionAndDebugTarget _deployExecutionAndDebugTarget;

	private CompileTarget _compileTarget;

	public string TargetName => GetType().ToString();

	[Import]
	public ITargetCommunication TargetLink { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	public IDeployTarget DeployTarget
	{
		get
		{
			if (_deployExecutionAndDebugTarget == null)
			{
				_deployExecutionAndDebugTarget = Host.CreateInstance<DeployExecutionAndDebugTarget>();
			}
			return _deployExecutionAndDebugTarget;
		}
	}

	public IExecutionTarget ExecutionTarget => DeployTarget as IExecutionTarget;

	public IDebugTarget DebugTarget => DeployTarget as IDebugTarget;

	public ICompileTarget CompileTarget
	{
		get
		{
			if (_compileTarget == null)
			{
				_compileTarget = Host.CreateInstance<CompileTarget>();
			}
			return _compileTarget;
		}
	}

	public TargetCompilerServices()
	{
	}

	public override void Attach(Envoy associatedItem)
	{
		base.Attach(associatedItem);
	}

	public override void Detach()
	{
		base.Detach();
	}

	public TargetCompilerServices(ICompositionHost host)
	{
		Host = host;
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool isDisposing)
	{
		if (isDisposing)
		{
			if (_deployExecutionAndDebugTarget != null)
			{
				_deployExecutionAndDebugTarget.Dispose();
			}
			if (_compileTarget != null)
			{
				_compileTarget.Dispose();
			}
		}
	}
}

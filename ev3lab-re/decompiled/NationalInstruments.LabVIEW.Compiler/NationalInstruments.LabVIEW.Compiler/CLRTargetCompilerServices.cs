using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.LabVIEW.Compiler;

[BindsToModelDefinitionType("InProcessCLRTarget")]
[ExportProjectService("NationalInstruments.LabVIEW.Compiler.ITargetCompilerServices")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT015:TypeNamesDoNotUseMfcConventions", Justification = "TODO")]
public class CLRTargetCompilerServices : TargetServices
{
	private bool _disposed;

	private CLRDeployTarget _deployTarget;

	private CLRExecutionTarget _executionTarget;

	private CLRCompileTarget _compileTarget;

	public string TargetName => GetType().ToString();

	[Import]
	public ICompositionHost Host { get; set; }

	public override IDeployTarget DeployTarget
	{
		get
		{
			if (_deployTarget == null)
			{
				_deployTarget = new CLRDeployTarget(Host);
			}
			return _deployTarget;
		}
	}

	public override IExecutionTarget ExecutionTarget
	{
		get
		{
			if (_executionTarget == null)
			{
				_executionTarget = new CLRExecutionTarget();
			}
			return _executionTarget;
		}
	}

	public override IDebugTarget DebugTarget => null;

	public override ICompileTarget CompileTarget
	{
		get
		{
			if (_compileTarget == null)
			{
				_compileTarget = new CLRCompileTarget(Host);
			}
			return _compileTarget;
		}
	}

	public CLRTargetCompilerServices()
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

	internal CLRTargetCompilerServices(ICompositionHost host)
	{
		Host = host;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	protected override void Dispose(bool isDisposing)
	{
		if (!_disposed)
		{
			if (isDisposing)
			{
				if (_deployTarget != null)
				{
					_deployTarget.Dispose();
				}
				if (_executionTarget != null)
				{
					_executionTarget.Dispose();
				}
				if (_compileTarget != null)
				{
					_compileTarget.Dispose();
				}
			}
			_disposed = true;
		}
		base.Dispose(isDisposing);
	}
}

using System;
using System.Linq;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.LabVIEW.Compiler;

public abstract class TargetServices : ProjectService, ITargetCompilerServices, IDisposable
{
	private TargetEnvoy _targetEnvoy;

	public abstract ICompileTarget CompileTarget { get; }

	public abstract IDeployTarget DeployTarget { get; }

	public abstract IExecutionTarget ExecutionTarget { get; }

	public abstract IDebugTarget DebugTarget { get; }

	public override void Attach(Envoy associatedItem)
	{
		_targetEnvoy = associatedItem as TargetEnvoy;
		_targetEnvoy.VerifyValueIsNotNull("_targetEnvoy");
		base.Attach(associatedItem);
		ExecutionTarget.VIActivationEvent += VIActivationHandler;
	}

	public override void Detach()
	{
		ExecutionTarget.VIActivationEvent -= VIActivationHandler;
		_targetEnvoy = null;
		base.Detach();
	}

	protected void VIActivationHandler(object sender, VIActivationEventArg e)
	{
		if (_targetEnvoy == null || _targetEnvoy.ProjectItems.Count <= 0)
		{
			return;
		}
		foreach (SourceFileReference item in _targetEnvoy.ProjectItems.OfType<SourceFileReference>())
		{
			if (item.DocumentTypeIdentifier == "NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument" && string.Compare(item.Name.ToString(), e.SourceVIName, StringComparison.Ordinal) == 0 && item.Definition is VirtualInstrument virtualInnstrument)
			{
				VICompilerService.Reserve(virtualInnstrument, e.Activated);
				break;
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
	}
}

using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Shell;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal sealed class SetBusyLock : IDisposable
{
	private StudioWindow _owner;

	internal SetBusyLock(StudioWindow owner)
	{
		_owner = owner;
	}

	~SetBusyLock()
	{
		if (_owner != null)
		{
			_owner.UnsetBusy();
		}
	}

	public void Dispose()
	{
		if (_owner != null)
		{
			_owner.UnsetBusy();
			_owner = null;
		}
		GC.SuppressFinalize(this);
	}
}

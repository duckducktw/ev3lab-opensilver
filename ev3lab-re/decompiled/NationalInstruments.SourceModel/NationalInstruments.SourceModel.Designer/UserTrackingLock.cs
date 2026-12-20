using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal sealed class UserTrackingLock : IDisposable
{
	private bool _disposed;

	private DesignerEditControl _editControl;

	internal UserTrackingLock(DesignerEditControl designer)
	{
		_editControl = designer;
	}

	~UserTrackingLock()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
		Dispose(disposing: true);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "disposing", Justification = "TODO")]
	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			_editControl.FinishUserTracking();
		}
	}
}

using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal sealed class AtomicActionLock : IDisposable
{
	private bool _disposed;

	private TransactionManager _transactionManager;

	internal AtomicActionLock(TransactionManager transactionManager)
	{
		_transactionManager = transactionManager;
	}

	~AtomicActionLock()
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
			_transactionManager.EndAtomicAction();
		}
	}
}

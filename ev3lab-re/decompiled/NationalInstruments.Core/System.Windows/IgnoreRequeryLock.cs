namespace System.Windows;

internal class IgnoreRequeryLock : IDisposable
{
	private bool _disposed;

	internal IgnoreRequeryLock()
	{
	}

	~IgnoreRequeryLock()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
		Dispose(disposing: true);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			NiCommandCompat.IgnoreInvalidateRequeryCount--;
		}
	}
}

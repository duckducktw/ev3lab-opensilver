namespace System.IO.IsolatedStorage;

public interface IIsolatedStorageOutput : IDisposable
{
	long Quota { get; }

	Stream OutputStream { get; }
}

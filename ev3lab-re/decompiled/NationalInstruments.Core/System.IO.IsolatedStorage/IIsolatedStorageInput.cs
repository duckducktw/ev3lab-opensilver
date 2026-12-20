namespace System.IO.IsolatedStorage;

public interface IIsolatedStorageInput : IDisposable
{
	Stream InputStream { get; }
}

namespace System.IO.IsolatedStorage;

internal class IsolatedStorageOutput : IsolatedStorageUser, IIsolatedStorageOutput, IDisposable
{
	private Stream _stream;

	private IsolatedStorageFile _file;

	public long Quota => _file.Quota;

	public Stream OutputStream => _stream;

	public IsolatedStorageOutput(string filename, IsolatedStorageScope scope)
	{
		_file = DefaultStorage(scope);
		_stream = new IsolatedStorageFileStream(filename, FileMode.Create, _file);
	}

	public void Dispose()
	{
		_stream.Dispose();
		_file.Dispose();
	}
}

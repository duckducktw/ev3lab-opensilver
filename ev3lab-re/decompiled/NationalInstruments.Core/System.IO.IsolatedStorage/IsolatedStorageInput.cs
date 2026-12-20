namespace System.IO.IsolatedStorage;

internal class IsolatedStorageInput : IsolatedStorageUser, IIsolatedStorageInput, IDisposable
{
	private Stream _stream;

	private IsolatedStorageFile _file;

	public Stream InputStream => _stream;

	public IsolatedStorageInput(string filename, IsolatedStorageScope scope)
	{
		_file = DefaultStorage(scope);
		_stream = new IsolatedStorageFileStream(filename, FileMode.OpenOrCreate, _file);
	}

	public void Dispose()
	{
		_stream.Dispose();
		_file.Dispose();
	}
}

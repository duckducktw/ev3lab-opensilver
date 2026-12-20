using System.IO;
using ICSharpCode.SharpZipLib.Silverlight.Zip;

namespace NationalInstruments.SourceModel.Storage;

public class InMemoryStaticDataSource : IStaticDataSource
{
	private byte[] _source;

	public InMemoryStaticDataSource(byte[] source)
	{
		_source = source;
	}

	public Stream GetSource()
	{
		return new MemoryStream(_source, writable: false);
	}
}

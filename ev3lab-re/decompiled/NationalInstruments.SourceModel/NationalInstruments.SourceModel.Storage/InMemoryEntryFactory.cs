using ICSharpCode.SharpZipLib.Silverlight.Core;
using ICSharpCode.SharpZipLib.Silverlight.Zip;

namespace NationalInstruments.SourceModel.Storage;

public class InMemoryEntryFactory : IEntryFactory
{
	private ZipEntryFactory _zipEntryFactory;

	public INameTransform NameTransform
	{
		get
		{
			return _zipEntryFactory.NameTransform;
		}
		set
		{
			_zipEntryFactory.NameTransform = value;
		}
	}

	public InMemoryEntryFactory()
	{
		_zipEntryFactory = new ZipEntryFactory();
	}

	public ZipEntry MakeDirectoryEntry(string directoryName, bool useFileSystem)
	{
		return _zipEntryFactory.MakeDirectoryEntry(directoryName, useFileSystem);
	}

	public ZipEntry MakeDirectoryEntry(string directoryName)
	{
		return _zipEntryFactory.MakeDirectoryEntry(directoryName, useFileSystem: false);
	}

	public ZipEntry MakeFileEntry(string fileName, bool useFileSystem)
	{
		return _zipEntryFactory.MakeFileEntry(fileName, useFileSystem);
	}

	public ZipEntry MakeFileEntry(string fileName)
	{
		return _zipEntryFactory.MakeFileEntry(fileName, useFileSystem: false);
	}
}

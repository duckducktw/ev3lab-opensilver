using ICSharpCode.SharpZipLib.Silverlight.Core;

namespace ICSharpCode.SharpZipLib.Silverlight.Zip;

public interface IEntryFactory
{
	INameTransform NameTransform { get; set; }

	ZipEntry MakeFileEntry(string fileName);

	ZipEntry MakeFileEntry(string fileName, bool useFileSystem);

	ZipEntry MakeDirectoryEntry(string directoryName);

	ZipEntry MakeDirectoryEntry(string directoryName, bool useFileSystem);
}

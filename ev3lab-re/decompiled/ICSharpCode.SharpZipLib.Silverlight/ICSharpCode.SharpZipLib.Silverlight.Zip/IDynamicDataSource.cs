using System.IO;

namespace ICSharpCode.SharpZipLib.Silverlight.Zip;

public interface IDynamicDataSource
{
	Stream GetSource(ZipEntry entry, string name);
}

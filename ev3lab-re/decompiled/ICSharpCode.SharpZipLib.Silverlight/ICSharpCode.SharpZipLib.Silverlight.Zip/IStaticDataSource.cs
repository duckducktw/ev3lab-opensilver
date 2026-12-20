using System.IO;

namespace ICSharpCode.SharpZipLib.Silverlight.Zip;

public interface IStaticDataSource
{
	Stream GetSource();
}

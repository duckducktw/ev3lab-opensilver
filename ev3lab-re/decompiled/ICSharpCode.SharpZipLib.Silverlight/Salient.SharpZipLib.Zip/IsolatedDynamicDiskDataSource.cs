using System.IO;
using System.IO.IsolatedStorage;
using ICSharpCode.SharpZipLib.Silverlight.Zip;

namespace Salient.SharpZipLib.Zip;

public class IsolatedDynamicDiskDataSource : IDynamicDataSource
{
	public Stream GetSource(ZipEntry entry, string name)
	{
		Stream result = null;
		if (name != null)
		{
			using IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();
			result = isolatedStorageFile.OpenFile(name, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		return result;
	}
}

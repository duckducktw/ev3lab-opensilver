using System.IO;
using System.IO.IsolatedStorage;
using ICSharpCode.SharpZipLib.Silverlight.Zip;

namespace Salient.SharpZipLib.Zip;

public class IsolatedStaticDiskDataSource : IStaticDataSource
{
	private string fileName_;

	public IsolatedStaticDiskDataSource(string fileName)
	{
		fileName_ = fileName;
	}

	public Stream GetSource()
	{
		using IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();
		return isolatedStorageFile.OpenFile(fileName_, FileMode.Open, FileAccess.Read, FileShare.Read);
	}
}

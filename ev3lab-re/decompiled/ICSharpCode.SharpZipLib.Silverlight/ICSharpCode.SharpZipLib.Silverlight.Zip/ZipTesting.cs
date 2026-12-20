using System.IO;

namespace ICSharpCode.SharpZipLib.Silverlight.Zip;

public static class ZipTesting
{
	public static bool TestArchive(byte[] data)
	{
		return TestArchive(data, null);
	}

	public static bool TestArchive(byte[] data, string password)
	{
		using MemoryStream stream = new MemoryStream(data);
		using ZipFile zipFile = new ZipFile(stream);
		zipFile.Password = password;
		return zipFile.TestArchive(testData: true);
	}
}

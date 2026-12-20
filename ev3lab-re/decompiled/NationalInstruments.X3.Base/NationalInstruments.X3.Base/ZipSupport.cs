using System.IO;
using ICSharpCode.SharpZipLib.Silverlight.Core;
using ICSharpCode.SharpZipLib.Silverlight.Zip;

namespace NationalInstruments.X3.Base;

public static class ZipSupport
{
	public static void ExtractZipFile(string archiveFilenameIn, string password, string outFolder)
	{
		ZipFile zipFile = null;
		try
		{
			FileStream file = File.OpenRead(archiveFilenameIn);
			zipFile = new ZipFile(file);
			if (!string.IsNullOrEmpty(password))
			{
				zipFile.Password = password;
			}
			foreach (ZipEntry item in zipFile)
			{
				if (item.IsFile)
				{
					string name = item.Name;
					byte[] buffer = new byte[4096];
					Stream inputStream = zipFile.GetInputStream(item);
					string path = Path.Combine(outFolder, name);
					string directoryName = Path.GetDirectoryName(path);
					if (directoryName.Length > 0)
					{
						Directory.CreateDirectory(directoryName);
					}
					using FileStream destination = File.Create(path);
					StreamUtils.Copy(inputStream, destination, buffer);
				}
			}
		}
		finally
		{
			if (zipFile != null)
			{
				zipFile.IsStreamOwner = true;
				zipFile.Close();
			}
		}
	}
}

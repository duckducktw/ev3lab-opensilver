using System;
using System.IO;
using System.IO.IsolatedStorage;
using ICSharpCode.SharpZipLib.Silverlight.Zip;

namespace Salient.SharpZipLib.Zip;

public class IsolatedDiskArchiveStorage : BaseArchiveStorage
{
	private readonly string fileName_;

	private string temporaryName_;

	private Stream temporaryStream_;

	public IsolatedDiskArchiveStorage(IsolatedZipFile file)
		: this(file, FileUpdateMode.Safe)
	{
	}

	public IsolatedDiskArchiveStorage(IsolatedZipFile file, FileUpdateMode updateMode)
		: base(updateMode)
	{
		if (file.Name == null)
		{
			throw new ZipException("Cant handle non file archives");
		}
		fileName_ = file.Name;
	}

	public override Stream ConvertTemporaryToFinal()
	{
		if (temporaryStream_ == null)
		{
			throw new ZipException("No temporary stream has been created");
		}
		string tempFileName = GetTempFileName(fileName_, makeTempFile: false);
		bool flag = false;
		IsolatedStorageFile userStoreForApplication = IsolatedStorageFile.GetUserStoreForApplication();
		try
		{
			temporaryStream_.Close();
			userStoreForApplication.MoveFile(fileName_, tempFileName);
			userStoreForApplication.MoveFile(temporaryName_, fileName_);
			flag = true;
			userStoreForApplication.DeleteFile(tempFileName);
			return userStoreForApplication.OpenFile(fileName_, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		catch (Exception)
		{
			if (!flag)
			{
				userStoreForApplication.MoveFile(tempFileName, fileName_);
				userStoreForApplication.DeleteFile(temporaryName_);
			}
			throw;
		}
	}

	public override void Dispose()
	{
		if (temporaryStream_ != null)
		{
			temporaryStream_.Close();
		}
	}

	public override Stream GetTemporaryOutput()
	{
		if (temporaryName_ != null)
		{
			temporaryName_ = GetTempFileName(temporaryName_, makeTempFile: true);
			using IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();
			temporaryStream_ = isolatedStorageFile.OpenFile(temporaryName_, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
		}
		else
		{
			temporaryName_ = Guid.NewGuid().ToString("N");
			using IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();
			temporaryStream_ = isolatedStorageFile.OpenFile(temporaryName_, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
		}
		return temporaryStream_;
	}

	public override Stream MakeTemporaryCopy(Stream stream)
	{
		stream.Close();
		temporaryName_ = GetTempFileName(fileName_, makeTempFile: true);
		using (IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication())
		{
			isolatedStorageFile.CopyFile(fileName_, temporaryName_);
			temporaryStream_ = isolatedStorageFile.OpenFile(temporaryName_, FileMode.Open, FileAccess.ReadWrite);
		}
		return temporaryStream_;
	}

	public override Stream OpenForDirectUpdate(Stream stream)
	{
		if (stream == null || !stream.CanWrite)
		{
			stream?.Close();
			using IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();
			return isolatedStorageFile.OpenFile(fileName_, FileMode.Open, FileAccess.ReadWrite);
		}
		return stream;
	}

	private static string GetTempFileName(string original, bool makeTempFile)
	{
		string text = null;
		if (original == null)
		{
			text = Guid.NewGuid().ToString("N");
		}
		else
		{
			int num = 0;
			int second = DateTime.Now.Second;
			using IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();
			while (text == null)
			{
				num++;
				string text2 = $"{original}.{second}{num}.tmp";
				if (isolatedStorageFile.FileExists(text2))
				{
					continue;
				}
				if (makeTempFile)
				{
					try
					{
						using (isolatedStorageFile.CreateFile(text2))
						{
						}
						text = text2;
					}
					catch
					{
						second = DateTime.Now.Second;
					}
				}
				else
				{
					text = text2;
				}
			}
		}
		return text;
	}
}

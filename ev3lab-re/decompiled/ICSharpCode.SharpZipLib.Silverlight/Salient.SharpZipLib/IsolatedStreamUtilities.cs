using System;
using System.IO;
using System.IO.IsolatedStorage;

namespace Salient.SharpZipLib;

public static class IsolatedStreamUtilities
{
	public static void CopyFile(this IsolatedStorageFile store, string source, string target)
	{
		using IsolatedStorageFileStream isolatedStorageFileStream = store.OpenFile(source, FileMode.Open);
		using IsolatedStorageFileStream destination = store.CreateFile(target);
		isolatedStorageFileStream.CopyTo(destination);
	}

	public static long GetFilesize(string filename)
	{
		using IsolatedStorageFile store = IsolatedStorageFile.GetUserStoreForApplication();
		return store.GetFileSize(filename);
	}

	public static long GetFileSize(this IsolatedStorageFile store, string filename)
	{
		using IsolatedStorageFileStream isolatedStorageFileStream = store.OpenFile(filename, FileMode.Open, FileAccess.Read, FileShare.Read);
		return isolatedStorageFileStream.Length;
	}

	public static void CopyTo(this MemoryStream src, Stream dest)
	{
		dest.Write(src.GetBuffer(), (int)src.Position, (int)(src.Length - src.Position));
	}

	public static void CopyTo(this Stream src, MemoryStream dest)
	{
		if (src.CanSeek)
		{
			int i = (int)dest.Position;
			int num = (int)(src.Length - src.Position) + i;
			dest.SetLength(num);
			for (; i < num; i += src.Read(dest.GetBuffer(), i, num - i))
			{
			}
		}
		else
		{
			src.CopyTo(dest);
		}
	}

	public static void CopyTo(this Stream src, Stream dest)
	{
		int num = (src.CanSeek ? Math.Min((int)(src.Length - src.Position), 8192) : 8192);
		byte[] array = new byte[num];
		int num2;
		do
		{
			num2 = src.Read(array, 0, array.Length);
			dest.Write(array, 0, num2);
		}
		while (num2 != 0);
	}

	public static void MoveFile(this IsolatedStorageFile store, string source, string target)
	{
		CopyFile(store, source, target);
		store.DeleteFile(source);
	}
}

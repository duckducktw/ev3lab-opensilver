using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Threading;
using ICSharpCode.SharpZipLib.Silverlight.Zip;
using NationalInstruments.Web.StorageServices.Project;

namespace NationalInstruments.Web.StorageServices.Internal;

internal static class Extensions
{
	private class FreeSynchronizationContext : SynchronizationContext
	{
		public override void Post(SendOrPostCallback d, object state)
		{
			d(state);
		}

		public override void Send(SendOrPostCallback d, object state)
		{
			d(state);
		}
	}

	private static Stream GetSeekableStream(Stream stream)
	{
		if (stream.CanSeek)
		{
			return stream;
		}
		MemoryStream memoryStream = new MemoryStream();
		MemoryStream result = memoryStream;
		try
		{
			byte[] array = new byte[4096];
			int num;
			do
			{
				num = stream.Read(array, 0, array.Length);
				memoryStream.Write(array, 0, num);
			}
			while (num > 0);
			memoryStream.Position = 0L;
			memoryStream = null;
			return result;
		}
		finally
		{
			memoryStream?.Dispose();
		}
	}

	public static byte[] PackageZip(this IList<ZipData> items)
	{
		MemoryStream memoryStream = new MemoryStream();
		MemoryStream memoryStream2 = memoryStream;
		try
		{
			using ZipOutputStream zipOutputStream = new ZipOutputStream(memoryStream);
			memoryStream2 = null;
			foreach (ZipData item in items)
			{
				ZipEntry zipEntry = new ZipEntry(item.Name);
				Stream seekableStream = GetSeekableStream(item.Stream);
				zipEntry.Size = seekableStream.Length;
				zipOutputStream.PutNextEntry(zipEntry);
				byte[] array = new byte[seekableStream.Length];
				seekableStream.Read(array, 0, array.Length);
				zipOutputStream.Write(array, 0, array.Length);
			}
			zipOutputStream.Finish();
			byte[] array2 = new byte[memoryStream.Length];
			memoryStream.Position = 0L;
			memoryStream.Read(array2, 0, array2.Length);
			return array2;
		}
		finally
		{
			memoryStream2?.Dispose();
		}
	}

	public static void CreateProjectBundle(this IReadOnlyProjectProvider provider, AsyncOperation operation, Action<AsyncOperation, byte[]> onSuccess, Action<AsyncOperation, Exception> onError)
	{
		provider.CreateProjectBundle(operation, onSuccess, onError, new List<ZipData>());
	}

	public static void CreateProjectBundle(this IReadOnlyProjectProvider provider, AsyncOperation operation, Action<AsyncOperation, byte[]> onSuccess, Action<AsyncOperation, Exception> onError, IList<ZipData> additionalFiles)
	{
		provider.GetItemsAsync(null, (GetItemsCompletedEventArgs args) =>
		{
			if (args.Error != null)
			{
				onError(operation, args.Error);
			}
			else
			{
				ProjectItemMetadata[] items = args.GetItems();
				int count = items.Length;
				List<ZipData> items2 = new List<ZipData>();
				if (count == 0)
				{
					items2.AddRange(additionalFiles);
					byte[] arg = items2.PackageZip();
					onSuccess(operation, arg);
				}
				else
				{
					bool itemReadError = false;
					object lockObject = new object();
					ProjectItemMetadata[] array = items;
					foreach (ProjectItemMetadata projectItemMetadata in array)
					{
						provider.ReadItemAsync(projectItemMetadata.Id, projectItemMetadata.Id, (ReadItemCompletedEventArgs itemArgs) =>
						{
							lock (lockObject)
							{
								if (!itemReadError)
								{
									if (itemArgs.Error != null)
									{
										itemReadError = true;
										onError(operation, itemArgs.Error);
									}
									else
									{
										items2.Add(new ZipData(itemArgs.UserState.ToString(), itemArgs.Stream));
										count--;
										if (count == 0)
										{
											items2.AddRange(additionalFiles);
											byte[] arg2 = items2.PackageZip();
											onSuccess(operation, arg2);
										}
									}
								}
							}
						}, new FreeSynchronizationContext());
					}
				}
			}
		}, new FreeSynchronizationContext());
	}
}

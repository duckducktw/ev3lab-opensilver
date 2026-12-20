using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading;
using ICSharpCode.SharpZipLib.Silverlight.Zip;
using NationalInstruments.Web.StorageServices.Project;

namespace NationalInstruments.Web.StorageServices.Internal;

internal class ZipProjectProvider : ReadOnlyProjectProvider
{
	private Dictionary<string, Stream> _entryMap;

	public override StorageType StorageType => StorageType.ZipStorage;

	public ZipProjectProvider(Stream zipStream)
		: base("noID", validateIds: false)
	{
		_entryMap = GetMap(zipStream);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Stream ReadFileFromZipStream(Stream zipInputStream, long size)
	{
		byte[] array = new byte[size];
		zipInputStream.Read(array, 0, array.Length);
		MemoryStream memoryStream = new MemoryStream();
		MemoryStream result = memoryStream;
		try
		{
			memoryStream.Write(array, 0, array.Length);
			memoryStream.Position = 0L;
			memoryStream = null;
			return result;
		}
		finally
		{
			memoryStream?.Dispose();
		}
	}

	private Dictionary<string, Stream> GetMap(Stream zipStream)
	{
		Dictionary<string, Stream> dictionary = new Dictionary<string, Stream>();
		using ZipInputStream zipInputStream = new ZipInputStream(zipStream);
		ZipEntry nextEntry;
		while ((nextEntry = zipInputStream.GetNextEntry()) != null)
		{
			if (!nextEntry.IsDirectory)
			{
				Stream value = ReadFileFromZipStream(zipInputStream, nextEntry.Size);
				dictionary.Add(nextEntry.Name, value);
			}
		}
		return dictionary;
	}

	public override void GetItemsAsync(object userState, Action<GetItemsCompletedEventArgs> completedAction, SynchronizationContext context)
	{
		ProjectItemMetadata[] items = _entryMap.Keys.Select((string x) => new ProjectItemMetadata(x, DateTime.Now.ToUniversalTime())).ToArray();
		completedAction(new GetItemsCompletedEventArgs(items, null, canceled: false, userState));
	}

	public override void ReadItemAsyncCore(string id, object userState, Action<ReadItemCompletedEventArgs> completedAction, SynchronizationContext context)
	{
		Stream value = null;
		Exception error = null;
		if (!_entryMap.TryGetValue(id, out value))
		{
			error = new FileNotFoundException();
		}
		completedAction(new ReadItemCompletedEventArgs(value, error, canceled: false, userState));
	}

	public override void ReadMetadataAsync(object userState, Action<ReadMetadataCompletedEventArgs> callback)
	{
		throw new NotImplementedException();
	}
}

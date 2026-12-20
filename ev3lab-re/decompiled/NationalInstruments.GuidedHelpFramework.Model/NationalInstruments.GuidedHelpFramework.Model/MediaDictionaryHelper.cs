using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using ICSharpCode.SharpZipLib.Silverlight.Zip;
using NationalInstruments.Composition;
using NationalInstruments.GuidedHelpFramework.Model.Interfaces;
using NationalInstruments.SourceModel.Storage;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export]
public class MediaDictionaryHelper : IPartImportsSatisfiedNotification
{
	private string _zipFileName;

	[Import(typeof(ICompositionHost))]
	public ICompositionHost Host { get; set; }

	[Import(typeof(IProductInfo))]
	public IProductInfo ProductResources { get; set; }

	[Import(typeof(ArbitraryFileHelper))]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	public List<KeyValuePair<string, byte[]>> ReadDictionaryFromZip()
	{
		List<KeyValuePair<string, byte[]>> list = new List<KeyValuePair<string, byte[]>>();
		using MemoryStream memoryStream = ArbitraryFileHelper.ReadFileFromProject(_zipFileName);
		if (memoryStream == null)
		{
			return list;
		}
		try
		{
			using ZipFile zipFile = new ZipFile(memoryStream);
			for (int i = 0; i < zipFile.Count; i++)
			{
				string name = zipFile[i].Name;
				ZipEntry entry = zipFile.GetEntry(name);
				using Stream stream = zipFile.GetInputStream(entry);
				using MemoryStream memoryStream2 = new MemoryStream();
				stream.CopyTo(memoryStream2);
				list.Add(new KeyValuePair<string, byte[]>(name, memoryStream2.ToArray()));
			}
			return list;
		}
		catch (Exception)
		{
			throw;
		}
	}

	public void WriteDictionaryToZip(MediaDictionary mediaDictionary, List<string> mediaKeyList)
	{
		if (!ArbitraryFileHelper.DoesFileExistInProject(_zipFileName))
		{
			throw new InvalidOperationException("The project you loaded does not contain an GuidedHelpAssets.laz file.");
		}
		try
		{
			using MemoryStream stream = new MemoryStream();
			using (ZipFile zipFile = new ZipFile(stream))
			{
				zipFile.EntryFactory = new InMemoryEntryFactory();
				zipFile.BeginUpdate();
				foreach (string key in mediaDictionary.FileKeyDictionary.Keys)
				{
					if (mediaKeyList.Contains(key) && !mediaDictionary.FileKeyDictionary[key].IsDiskPath)
					{
						zipFile.Add(new InMemoryStaticDataSource(mediaDictionary.FileKeyDictionary[key].Data), key);
					}
				}
				zipFile.CommitUpdate();
				zipFile.IsStreamOwner = false;
			}
			ArbitraryFileHelper.UpdateFileInProjectZip(_zipFileName, stream);
		}
		catch (Exception)
		{
			throw;
		}
	}

	public void OnImportsSatisfied()
	{
		if (ProductResources.ProductInfo.TryGetValue("ZipFileName", out var value))
		{
			_zipFileName = value;
		}
		else
		{
			_zipFileName = "GuidedHelpAssests.laz";
		}
	}
}

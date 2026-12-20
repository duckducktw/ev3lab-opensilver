using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Storage;

namespace NationalInstruments.ExternalFileSupport.Modeling;

[PartCreationPolicy(CreationPolicy.NonShared)]
[ModelDefinitionType("NationalInstruments.ExternalFileSupport.Modeling.ExternalFileType")]
[SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable", Justification = "Cifra said we can ignore this")]
[StaticBindingKeywords("ProjectItemDragDropDefaultService")]
[Export(typeof(ExternalFileType))]
[Export(typeof(Definition))]
public class ExternalFileType : Definition, IModel
{
	public const string ModelDefinitionTypeString = "NationalInstruments.ExternalFileSupport.Modeling.ExternalFileType";

	private Stream _storageStream;

	private ZipStorageManager ZipStorageManager
	{
		get
		{
			Project project = (Project)File.MainDefinition;
			return project.StorageManager as ZipStorageManager;
		}
	}

	public Stream TemporaryStorageStream
	{
		get
		{
			return _storageStream;
		}
		set
		{
			_storageStream = new MemoryStream();
			value.CopyTo(_storageStream);
			_storageStream.Position = 0L;
		}
	}

	public string RelativeFilePath { get; set; }

	public string LastKnownGoodFullFilePath { get; set; }

	public string ModelName => "External File";

	public IWiringBehavior DefaultWiringBehavior => null;

	public IList<ModelBatchRule> ModelBatchRules => new List<ModelBatchRule>();

	public void EmptyTemporaryStorageStream()
	{
		_storageStream.Close();
		_storageStream = null;
	}

	public void UpdateTemporaryStorageStream(MemoryStream stream)
	{
		EmptyTemporaryStorageStream();
		_storageStream = stream;
		_storageStream.Position = 0L;
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "It is the caller's stream. They must dispose.")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public MemoryStream GetReadableStream()
	{
		if (_storageStream != null)
		{
			MemoryStream memoryStream = new MemoryStream();
			_storageStream.Position = 0L;
			_storageStream.CopyTo(memoryStream);
			memoryStream.Position = 0L;
			return memoryStream;
		}
		if (ZipStorageManager != null && ZipStorageManager.FileExists(Path.GetFileName(RelativeFilePath), Path.GetDirectoryName(RelativeFilePath)))
		{
			MemoryStream ms = new MemoryStream();
			ZipStorageManager.OpenReadStreamSynchronously(RelativeFilePath, (Stream s, Exception e) =>
			{
				if (e == null)
				{
					s.CopyTo(ms);
					ms.Position = 0L;
				}
			});
			return ms;
		}
		return null;
	}

	public IModelGenerator CreateGenerator()
	{
		return File.Host.CreateInstance<ExternalFileTypeGenerator>();
	}

	protected override void OnDetach(ContentState oldState)
	{
		if (_storageStream != null)
		{
			_storageStream.Dispose();
			_storageStream = null;
		}
		base.OnDetach(oldState);
	}
}

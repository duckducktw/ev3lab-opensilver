using System.Collections.Generic;
using System.IO;
using NationalInstruments.ExternalFileSupport.Modeling;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.ExternalFileSupport;

[BindsToModelDefinitionType("NationalInstruments.ExternalFileSupport.Modeling.ExternalFileType")]
[ProvidedInterface("NationalInstruments.SourceModel.Envoys.IInitializeProjectItem")]
[ExportProjectService("NationalInstruments.SourceModel.Envoys.INotifyOnProjectSave")]
public class OnNotifyProjectSaveService : ProjectService, IProjectServiceInitialization, IInitializeProjectItem
{
	public override void OnProjectSave()
	{
		ExternalFileType externalFileType = AssociatedItem.Definition as ExternalFileType;
		if (externalFileType.TemporaryStorageStream != null)
		{
			Stream stream = AssociatedItem.Project.StorageManager.BeginSave(AssociatedItem, externalFileType.RelativeFilePath);
			externalFileType.TemporaryStorageStream.Position = 0L;
			externalFileType.TemporaryStorageStream.CopyTo(stream);
			AssociatedItem.Project.StorageManager.EndSave(stream, null, null, null);
			externalFileType.EmptyTemporaryStorageStream();
		}
	}

	public InitializeProjectItemResult InitializeItem(ref string replacementModelDefinitionType, ref IList<string> addKeywords, ref IList<string> removeKeywords)
	{
		return InitializeProjectItemResult.DoDefaultInitialization;
	}

	public void FinalizeInitialization()
	{
	}

	public void InitializeProject()
	{
	}

	public IProjectService BindToProjectItem(Envoy envoy)
	{
		Attach(envoy);
		return this;
	}
}

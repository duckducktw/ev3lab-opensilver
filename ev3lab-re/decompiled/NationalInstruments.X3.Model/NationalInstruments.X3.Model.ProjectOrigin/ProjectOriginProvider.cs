using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.Storage;

namespace NationalInstruments.X3.Model.ProjectOrigin;

[Export]
public class ProjectOriginProvider
{
	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public RelativePathSupport RelativePathSupport { get; set; }

	private string ProjectZipFilePath
	{
		get
		{
			if (DocumentManager.ActiveProject.StorageManager is ZipStorageManager zipStorageManager)
			{
				return zipStorageManager.BackingStorageFilename;
			}
			return null;
		}
	}

	public bool IsTemplate => ComputeOriginPathIfTemplate() != null;

	public string Origin
	{
		get
		{
			string text = ComputeOriginPathIfTemplate();
			if (text != null)
			{
				return text;
			}
			if (DocumentManager != null)
			{
				ProjectOriginModel projectOriginModel = DocumentManager.ActiveProject.ProjectOriginModel();
				if (projectOriginModel != null)
				{
					return projectOriginModel.Origin;
				}
			}
			return null;
		}
	}

	public string OriginDirectory
	{
		get
		{
			if (Origin == null)
			{
				return null;
			}
			return RelativePathSupport.AgnosticGetDirectoryName(Origin);
		}
	}

	public string LanguagePrefix
	{
		get
		{
			if (Origin == null)
			{
				return null;
			}
			string text = Origin;
			if (text.StartsWith("ev3InternalProjects_{27948217-5736-46B7-89C8-FFFCA33003D1}"))
			{
				text = text.Substring("ev3InternalProjects_{27948217-5736-46B7-89C8-FFFCA33003D1}".Length + 1);
			}
			return text.Split(new char[1] { '/' })[0];
		}
	}

	private string ComputeOriginPathIfTemplate()
	{
		return RelativePathSupport.ComputeTemplateProjectOriginPath(ProjectZipFilePath);
	}
}

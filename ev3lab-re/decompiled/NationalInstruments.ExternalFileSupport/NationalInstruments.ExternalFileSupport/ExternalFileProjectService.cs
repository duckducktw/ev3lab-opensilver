using System;
using System.Runtime.InteropServices.Automation;
using System.Windows.Media;
using NationalInstruments.ExternalFileSupport.Modeling;
using NationalInstruments.ProjectExplorer;
using NationalInstruments.ProjectExplorer.Modeling;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.ExternalFileSupport;

public class ExternalFileProjectService : ProjectService, IProjectItemInfo
{
	private string _fullFilePath;

	private string FullFilePath
	{
		get
		{
			if (_fullFilePath == null && IsDefinitionLoaded())
			{
				ExternalFileType externalFileType = AssociatedItem.Definition as ExternalFileType;
				_fullFilePath = AssociatedItem.Project.StorageManager.ResolveLocation(externalFileType.LastKnownGoodFullFilePath, externalFileType.RelativeFilePath);
			}
			return _fullFilePath;
		}
	}

	public ImageSource Icon => (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(ExternalFileProjectService), "Images/Question_16x16.png");

	public string DisplayName
	{
		get
		{
			if (!IsDefinitionLoaded())
			{
				AssociatedItem.BeginLoad(LoadComplete, AssociatedItem.Host.Dispatcher);
				return string.Empty;
			}
			return AssociatedItem.Project.StorageManager.GetFileName(FullFilePath);
		}
	}

	public string FullPath => FullFilePath;

	public bool CanHaveChildren => false;

	public bool CanAddChildren => false;

	public bool Hidden => false;

	private bool IsDefinitionLoaded()
	{
		return AssociatedItem.Definition != null;
	}

	private void LoadComplete(SourceFile sourceFile, Exception exception)
	{
		if (IsDefinitionLoaded())
		{
			AssociatedItem.GetProjectItem().OnPropertyChanged("Name");
			AssociatedItem.GetProjectItem().OnPropertyChanged("Icon");
		}
	}

	public void EditDocument()
	{
		dynamic val = AutomationFactory.CreateObject("WScript.Shell");
		IDisposable disposable = val;
		dynamic val2 = val;
		try
		{
			val2.Run(FullFilePath);
		}
		finally
		{
			disposable?.Dispose();
		}
	}

	public bool CanRename()
	{
		return false;
	}

	public void OnRename(string name)
	{
	}

	public void OnExpanded(bool isExpanded)
	{
	}
}

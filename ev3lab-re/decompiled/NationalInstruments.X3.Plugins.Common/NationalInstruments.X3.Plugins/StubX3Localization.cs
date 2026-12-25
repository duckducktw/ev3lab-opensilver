using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Plugins;

public class StubX3Localization : IX3Editor, INotifyPropertyChanged
{
	private class SilverlightOpenFileDialog : IX3OpenFileDialog
	{
		private OpenFileDialog dialog;

		public FileInfo File => dialog.File;

		public IEnumerable<FileInfo> Files
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public string Filter
		{
			get
			{
				return dialog.Filter;
			}
			set
			{
				dialog.Filter = value;
			}
		}

		public string InitialDirectory
		{
			get
			{
				return dialog.InitialDirectory;
			}
			set
			{
				dialog.InitialDirectory = value;
			}
		}

		public bool Multiselect
		{
			get
			{
				return dialog.Multiselect;
			}
			set
			{
				dialog.Multiselect = value;
			}
		}

		public SilverlightOpenFileDialog()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			dialog = new OpenFileDialog();
		}

		public void ShowDialog(Action<bool> showDialogFinished)
		{
			bool obj = dialog.ShowDialog() ?? false;
			showDialogFinished(obj);
		}
	}

	private class SilverlightSaveFileDialog : IX3SaveFileDialog
	{
		private SaveFileDialog dialog;

		public string DefaultFileName
		{
			get
			{
				return dialog.DefaultFileName;
			}
			set
			{
				dialog.DefaultFileName = value;
			}
		}

		public string FileName => dialog.SafeFileName;

		public string Filter
		{
			get
			{
				return dialog.Filter;
			}
			set
			{
				dialog.Filter = value;
			}
		}

		public string InitialDirectory
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		public SilverlightSaveFileDialog()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			dialog = new SaveFileDialog();
		}

		public Stream OpenFile()
		{
			return dialog.OpenFile();
		}

		public void ShowDialog(Action<bool> showDialogFinished)
		{
			bool obj = dialog.ShowDialog() ?? false;
			showDialogFinished(obj);
		}
	}

	private List<string> addedFiles = new List<string>();

	public bool DeveloperMode
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string InstalledProjectsRoot
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string LanguageString
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string ProjectExtensionPattern
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public IEnumerable<string> RecentProjects
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string RecentProjectsPropertyName
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string ResourcesRoot
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public bool TeacherVersion
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string WebServerRoot
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string FileNameAllowedCharacters => "0-9, A-Z, space";

	public string FileNameRegexPattern => "^[0-9a-zA-Z ]*\\.r[gs]f$";

	public string InternalProjectsRoot
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public bool MuteLobbySound
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public int MaxFileNameLength => 31;

	public bool EditableThirdPartyControls
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public event EventHandler ApplicationExit;

	public event PropertyChangedEventHandler PropertyChanged;

	public string GetLocalizedString(string resource, string identifier)
	{
		return identifier switch
		{
			"StatusRecorded" => "Recorded {0} seconds.", 
			"StatusRecording" => "Recording from microphone: {0} seconds left.", 
			_ => identifier, 
		};
	}

	public void CreateNewDataloggingProject()
	{
		throw new NotImplementedException();
	}

	public void CreateNewProgrammingProject()
	{
		throw new NotImplementedException();
	}

	public void CreateNewProjectFromTemplate(string path)
	{
		throw new NotImplementedException();
	}

	public string GetPathFromProjectPathAndLinkName(string projectPath, string linkName)
	{
		throw new NotImplementedException();
	}

	public void HighlightBlockInPalette(string blockName)
	{
		throw new NotImplementedException();
	}

	public string GetFontFamilyStringWithFallbacks(string primaryFontFamilyString)
	{
		throw new NotImplementedException();
	}

	public void OpenPdf(string path)
	{
		throw new NotImplementedException();
	}

	public void OpenProject(string path)
	{
		throw new NotImplementedException();
	}

	public void OpenUrl(string urlString)
	{
		throw new NotImplementedException();
	}

	public void ShowOpenProjectDialog()
	{
		throw new NotImplementedException();
	}

	public bool AddFileToCurrentProject(string filename, byte[] data, bool overwrite)
	{
		addedFiles.Add(filename);
		return true;
	}

	public bool IsFileNameForProjectUnique(string filename)
	{
		return !addedFiles.Contains(filename);
	}

	public bool IsFileNameForProjectValidCharacters(string filename)
	{
		return true;
	}

	public bool IsFileNameForProjectValidLength(string filename)
	{
		return true;
	}

	public IX3OpenFileDialog CreateOpenFileDialog()
	{
		return (IX3OpenFileDialog)(object)new SilverlightOpenFileDialog();
	}

	public IX3SaveFileDialog CreateSaveFileDialog()
	{
		return (IX3SaveFileDialog)(object)new SilverlightSaveFileDialog();
	}

	public void MP3ToWavConvert(string filePath, Action<byte[]> callback)
	{
	}

	public void ShowMessageDialog(string message, string button0Text, string button1Text, string button2Text, Action<IX3EditorDialogResponse> callback)
	{
		throw new NotImplementedException();
	}

	public void PromptAndAddFileToMediaDictionary(FrameworkElement visual, Action<string> callback)
	{
		throw new NotImplementedException();
	}

	public void ShowStringPromptDialog(string message, string button0Text, string filterRegexPattern, string regexValidationErrorMessage, int stringMaxLength, string dialogTitle, string watermarkText, Action<IX3EditorDialogResponse, string> callback)
	{
		throw new NotImplementedException();
	}

	public bool ConvertAndAddImageToCurrentProject(string fileName, byte[] data, bool overwrite)
	{
		throw new NotImplementedException();
	}

	public void ShowWarningDialog(string message, string button0Text, string button1Text, string button2Text, Action<IX3EditorDialogResponse> callback)
	{
		throw new NotImplementedException();
	}

	public void ShowErrorDialog(string message, string button0Text, string button1Text, string button2Text, Action<IX3EditorDialogResponse> callback)
	{
		throw new NotImplementedException();
	}

	public bool AllowDatalogging()
	{
		throw new NotImplementedException();
	}
}

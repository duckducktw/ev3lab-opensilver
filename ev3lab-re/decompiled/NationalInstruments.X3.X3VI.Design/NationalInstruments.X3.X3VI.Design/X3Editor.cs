using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.LauncherShared;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.ProjectOrigin;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.X3VI.Design;

[PartMetadata("ForRootCatalog", null)]
[Export(typeof(X3Editor))]
[Export(typeof(IX3Editor))]
[Export(typeof(IIsProjectNameValid))]
public class X3Editor : IX3Editor, INotifyPropertyChanged, IPartImportsSatisfiedNotification, IIsProjectNameValid
{
	public const string EditorHelpFolderPrefix = "ev3EditorHelpFolder_{1689CCBA-5432-490D-8C7D-E1C5304131DB}";

	[Import]
	public IClient Client { get; set; }

	[Import]
	public RecentFilesManager RecentFilesManager { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public MultiProjectSupport MultiProjectSupport { get; set; }

	[Import]
	public IOpenUrlHelper OpenUrlHelper { get; set; }

	[Import]
	public RelativePathSupportBase RelativePathSupportBase { get; set; }

	[Import]
	public X3LanguageProvider X3LanguageProvider { get; set; }

	[Import]
	public ITopLevelProjectProvider TopLevelProjectProvider { get; set; }

	[Import]
	public PreferencesManager PreferencesManager { get; set; }

	public string WebServerRoot => Client.GetUriForWebserver(Pseudopaths.WebServerDirectory).AbsoluteUri;

	public string LanguageString => X3LanguageProvider.LanguageString;

	public string InstalledProjectsRoot => Client.AbsolutizePath(Pseudopaths.ProjectsDirectory);

	public string InternalProjectsRoot => Client.AbsolutizePath(Pseudopaths.InternalProjectsDirectory);

	public string ResourcesRoot => Client.AbsolutizePath(Pseudopaths.ResourcesDirectory);

	public string ProjectExtensionPattern => "*.ev3";

	public string RecentProjectsPropertyName => "RecentProjects";

	public IEnumerable<string> RecentProjects
	{
		get
		{
			if (RecentFilesManager == null)
			{
				return null;
			}
			return RecentFilesManager.RecentFiles;
		}
	}

	public bool TeacherVersion => ConfigTokens.TeacherVersion;

	public bool DeveloperMode => ConfigTokens.DeveloperMode;

	public bool EditableThirdPartyControls => ConfigTokens.EditableThirdPartyControls;

	public int MaxFileNameLength => 31;

	public string FileNameAllowedCharacters => "ABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789 _-";

	public string FileNameRegexPattern => "[^0-9a-zA-Z _-]";

	public bool MuteLobbySound
	{
		get
		{
			return PreferencesManager.MuteLobbySound;
		}
		set
		{
			PreferencesManager.MuteLobbySound = value;
		}
	}

	public event EventHandler ApplicationExit;

	public event PropertyChangedEventHandler PropertyChanged;

	public void CreateNewProgrammingProject()
	{
		MultiProjectSupport.CreateNewProgrammingProject();
	}

	public void CreateNewDataloggingProject()
	{
		MultiProjectSupport.CreateNewDataloggingProject();
	}

	public void CreateNewProjectFromTemplate(string path)
	{
		MultiProjectSupport.CreateNewFromProjectTemplate(path);
	}

	public void OpenProject(string path)
	{
		MultiProjectSupport.OpenProject(path);
	}

	public void ShowOpenProjectDialog()
	{
		MultiProjectSupport.PromptAndOpenProject();
	}

	public IX3OpenFileDialog CreateOpenFileDialog()
	{
		return new X3OpenFileDialog(Client);
	}

	public IX3SaveFileDialog CreateSaveFileDialog()
	{
		return new X3SaveFileDialog(Client);
	}

	public void PromptAndAddFileToMediaDictionary(FrameworkElement visual, Action<string> callback)
	{
		if (ConfigTokens.DiskImagesAndVideos)
		{
			DiskFileChildWindow diskFileChildWindow = new DiskFileChildWindow(multiplePaths: false, DiskFileChildWindow.DiskFileType.Any, (string[] array) =>
			{
				string obj = null;
				if (array.Length > 0)
				{
					string text = array[0];
					MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>(visual).MediaDictionary;
					obj = mediaDictionary.AddPath(Path.GetFileName(text), text);
				}
				callback(obj);
			});
			diskFileChildWindow.Show();
			return;
		}
		X3OpenFileDialog ofd = new X3OpenFileDialog(Client);
		ofd.Multiselect = false;
		ofd.ShowDialog((bool result) =>
		{
			string obj = null;
			try
			{
				if (!result)
				{
					return;
				}
				byte[] data;
				using (FileStream fileStream = ofd.File.OpenRead())
				{
					using (BinaryReader binaryReader = new BinaryReader(fileStream))
					{
						data = binaryReader.ReadBytes((int)fileStream.Length);
					}
					fileStream.Close();
				}
				MediaDictionary mediaDictionary = VisualTreeWalker.FindAncestorOrSelfDataContextOfType<GuidedHelpViewModel>(visual).MediaDictionary;
				obj = mediaDictionary.AddFile(ofd.File.Name, data);
			}
			catch (Exception)
			{
			}
			callback(obj);
		});
	}

	public void ShowMessageDialog(string message, string button0Text, string button1Text, string button2Text, Action<IX3EditorDialogResponse> callback)
	{
		MessageDialog.ShowMessage(message, button0Text, () =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Button0);
			}
		}, button1Text, () =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Button1);
			}
		}, button2Text, () =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Button2);
			}
		}, () =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Close);
			}
		});
	}

	public void ShowWarningDialog(string message, string button0Text, string button1Text, string button2Text, Action<IX3EditorDialogResponse> callback)
	{
		MessageDialog.ShowWarning(message, button0Text, () =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Button0);
			}
		}, button1Text, () =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Button1);
			}
		}, button2Text, () =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Button2);
			}
		}, () =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Close);
			}
		});
	}

	public void ShowErrorDialog(string message, string button0Text, string button1Text, string button2Text, Action<IX3EditorDialogResponse> callback)
	{
		MessageDialog.ShowError(message, button0Text, () =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Button0);
			}
		}, button1Text, () =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Button1);
			}
		}, button2Text, () =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Button2);
			}
		}, () =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Close);
			}
		});
	}

	public void ShowStringPromptDialog(string message, string button0Text, string filterRegexPattern, string regexValidationErrorMessage, int stringMaxLength, string dialogTitle, string watermarkText, Action<IX3EditorDialogResponse, string> callback)
	{
		MessageDialog.ShowStringPrompt(message, button0Text, (string userString) =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Button0, userString);
			}
		}, () =>
		{
			if (callback != null)
			{
				callback(IX3EditorDialogResponse.Close, null);
			}
		}, filterRegexPattern, regexValidationErrorMessage, stringMaxLength, dialogTitle, watermarkText, null);
	}

	public void OpenPdf(string path)
	{
		if (path.StartsWith("ev3EditorHelpFolder_{1689CCBA-5432-490D-8C7D-E1C5304131DB}"))
		{
			path = path.Replace('/', Path.DirectorySeparatorChar);
			path = path.Replace("ev3EditorHelpFolder_{1689CCBA-5432-490D-8C7D-E1C5304131DB}", Path.Combine(Pseudopaths.EditorHelpDirectory, LanguageString));
			path = Client.AbsolutizePath(path);
		}
		Client.IssueRequest(new OpenPdfRequest
		{
			Path = path
		}, null);
	}

	public void OpenUrl(string urlString)
	{
		OpenUrlHelper.OpenUrl(urlString);
	}

	public void HighlightBlockInPalette(string blockName)
	{
		MenuRibbonProvider.HighlightBlockInPaletteCommand.Execute(blockName, null);
	}

	public string GetPathFromProjectPathAndLinkName(string projectPath, string linkName)
	{
		return RelativePathSupportBase.GetPathFromProjectPathAndLinkName(projectPath, linkName);
	}

	public string GetFontFamilyStringWithFallbacks(string primaryFontFamilyString)
	{
		return X3LanguageProvider.GetFontFamilyStringWithFallbacks(primaryFontFamilyString);
	}

	public void NotifyApplicationExit()
	{
		if (ApplicationExit != null)
		{
			ApplicationExit(null, null);
		}
	}

	public string GetLocalizedString(string resource, string key)
	{
		return X3Localizer.GetString(resource, key);
	}

	public bool ConvertAndAddImageToCurrentProject(string fileName, byte[] data, bool overwrite)
	{
		fileName = Path.GetFileNameWithoutExtension(fileName) + ".rgf";
		data = ConvertBitmapToRGF(data);
		return AddFileToCurrentProject(fileName, data, overwrite);
	}

	public bool AddFileToCurrentProject(string fileName, byte[] data, bool overwrite)
	{
		if (IsFileNameForProjectValidLength(fileName) && IsFileNameForProjectValidCharacters(fileName))
		{
			ArbitraryFileHelper activeX3ProjectInstanceExportedValue = TopLevelProjectProvider.GetActiveX3ProjectInstanceExportedValue<ArbitraryFileHelper>();
			if (activeX3ProjectInstanceExportedValue != null)
			{
				bool flag = activeX3ProjectInstanceExportedValue.DoesFileExistInProject(fileName);
				if (!flag)
				{
					using (MemoryStream stream = new MemoryStream(data))
					{
						activeX3ProjectInstanceExportedValue.AddFileToProject(fileName, stream);
					}
					return true;
				}
				if (flag && overwrite)
				{
					activeX3ProjectInstanceExportedValue.DeleteFileFromProject(fileName);
					using (MemoryStream stream2 = new MemoryStream(data))
					{
						activeX3ProjectInstanceExportedValue.AddFileToProject(fileName, stream2);
					}
					return true;
				}
			}
		}
		return false;
	}

	private static byte[] ConvertBitmapToRGF(byte[] data)
	{
		try
		{
			int num = (data[21] << 24) | (data[20] << 16) | (data[19] << 8) | data[18];
			int num2 = (data[25] << 24) | (data[24] << 16) | (data[23] << 8) | data[22];
			int num3 = (data[13] << 24) | (data[12] << 16) | (data[11] << 8) | data[10];
			int num4 = num2 * (num / 8 + ((num % 8 != 0) ? 1 : 0));
			byte[] array = new byte[num4 + 2];
			array[0] = (byte)num;
			array[1] = (byte)num2;
			BitArray bitArray = new BitArray(num4 * 8);
			int num5 = (4 - num * 3 % 4) % 4;
			int num6 = 0;
			int num7 = 0;
			for (int num8 = num2 - 1; num8 >= 0; num8--)
			{
				num6 = num3 + num8 * (num * 3 + num5);
				for (int i = 0; i < num; i++)
				{
					if (data[num6] == 0 && data[num6 + 1] == 0 && data[num6 + 2] == 0)
					{
						bitArray[num7] = true;
					}
					else
					{
						bitArray[num7] = false;
					}
					num6 += 3;
					num7++;
				}
				num7 += num7 % 8;
			}
			bitArray.CopyTo(array, 2);
			return array;
		}
		catch
		{
			return data;
		}
	}

	public bool IsFileNameForProjectValidLength(string fileName)
	{
		return fileName.Length <= MaxFileNameLength;
	}

	public bool IsFileNameForProjectValidCharacters(string fileName)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
		return !Regex.Match(fileNameWithoutExtension, FileNameRegexPattern).Success;
	}

	public bool IsFileNameForProjectUnique(string fileName)
	{
		ArbitraryFileHelper activeX3ProjectInstanceExportedValue = TopLevelProjectProvider.GetActiveX3ProjectInstanceExportedValue<ArbitraryFileHelper>();
		if (activeX3ProjectInstanceExportedValue != null)
		{
			return !activeX3ProjectInstanceExportedValue.DoesFileExistInProject(fileName);
		}
		return false;
	}

	public bool IsProjectNameValid(ICompositionHost host)
	{
		CurrentProjectSupport exportedValue = host.GetExportedValue<CurrentProjectSupport>();
		return exportedValue.IsProjectNameValid();
	}

	public void MP3ToWavConvert(string filePath, Action<byte[]> callback)
	{
		Client.IssueRequest(new MP3ToWavRequest
		{
			MP3FilePath = filePath
		}, (object s, RequestCompletedEventArgs args) =>
		{
			byte[] obj = null;
			if (args.Error == null && !args.Cancelled)
			{
				MP3ToWavResponse mP3ToWavResponse = args.Response as MP3ToWavResponse;
				if (mP3ToWavResponse.TempFilePath != null)
				{
					try
					{
						obj = File.ReadAllBytes(mP3ToWavResponse.TempFilePath);
						File.Delete(mP3ToWavResponse.TempFilePath);
					}
					catch
					{
					}
				}
			}
			callback(obj);
		});
	}

	private void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public void OnImportsSatisfied()
	{
		RecentFilesManager.PropertyChanged += RecentFilesManager_PropertyChanged;
	}

	private void RecentFilesManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		RaisePropertyChanged(RecentProjectsPropertyName);
	}

	public bool AllowDatalogging()
	{
		return ConfigTokens.DataloggingVersion;
	}
}

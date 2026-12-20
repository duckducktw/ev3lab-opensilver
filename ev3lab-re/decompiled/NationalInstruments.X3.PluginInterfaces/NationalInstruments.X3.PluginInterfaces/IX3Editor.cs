using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.X3.PluginInterfaces;

public interface IX3Editor : INotifyPropertyChanged
{
	string WebServerRoot { get; }

	string LanguageString { get; }

	string InstalledProjectsRoot { get; }

	string InternalProjectsRoot { get; }

	string ResourcesRoot { get; }

	string ProjectExtensionPattern { get; }

	string RecentProjectsPropertyName { get; }

	IEnumerable<string> RecentProjects { get; }

	bool TeacherVersion { get; }

	bool DeveloperMode { get; }

	bool EditableThirdPartyControls { get; }

	int MaxFileNameLength { get; }

	string FileNameAllowedCharacters { get; }

	string FileNameRegexPattern { get; }

	bool MuteLobbySound { get; set; }

	event EventHandler ApplicationExit;

	void CreateNewProgrammingProject();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Datalogging", Justification = "No")]
	void CreateNewDataloggingProject();

	void CreateNewProjectFromTemplate(string path);

	void OpenProject(string path);

	void ShowOpenProjectDialog();

	IX3OpenFileDialog CreateOpenFileDialog();

	IX3SaveFileDialog CreateSaveFileDialog();

	void PromptAndAddFileToMediaDictionary(FrameworkElement visual, Action<string> callback);

	void ShowMessageDialog(string message, string button0Text, string button1Text, string button2Text, Action<IX3EditorDialogResponse> callback);

	void ShowWarningDialog(string message, string button0Text, string button1Text, string button2Text, Action<IX3EditorDialogResponse> callback);

	void ShowErrorDialog(string message, string button0Text, string button1Text, string button2Text, Action<IX3EditorDialogResponse> callback);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Datalogging", Justification = "No")]
	bool AllowDatalogging();

	void ShowStringPromptDialog(string message, string button0Text, string filterRegexPattern, string regexValidationErrorMessage, int stringMaxLength, string dialogTitle, string watermarkText, Action<IX3EditorDialogResponse, string> callback);

	void OpenPdf(string path);

	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "string", Justification = "No.")]
	[SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#", Justification = "No.")]
	void OpenUrl(string urlString);

	void HighlightBlockInPalette(string blockName);

	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "string", Justification = "No.")]
	string GetFontFamilyStringWithFallbacks(string primaryFontFamilyString);

	string GetPathFromProjectPathAndLinkName(string projectPath, string linkName);

	string GetLocalizedString(string resource, string key);

	bool ConvertAndAddImageToCurrentProject(string fileName, byte[] data, bool overwrite);

	bool AddFileToCurrentProject(string fileName, byte[] data, bool overwrite);

	bool IsFileNameForProjectValidLength(string fileName);

	bool IsFileNameForProjectValidCharacters(string fileName);

	bool IsFileNameForProjectUnique(string fileName);

	void MP3ToWavConvert(string filePath, Action<byte[]> callback);
}

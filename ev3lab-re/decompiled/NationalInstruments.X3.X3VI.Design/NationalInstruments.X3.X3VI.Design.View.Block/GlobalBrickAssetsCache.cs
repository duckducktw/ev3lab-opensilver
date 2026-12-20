using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.PluginInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

[PartMetadata("ForRootCatalog", null)]
[Export(typeof(GlobalBrickAssetsCache))]
public class GlobalBrickAssetsCache : IPartImportsSatisfiedNotification
{
	private const string BuiltInCategoriesFile = "LEGOCategories.xml";

	private FileSelectorFolderViewModel _secretImageFolderViewModel;

	[Import]
	public IClient Client { get; set; }

	[Import]
	public IX3Editor X3Editor { get; set; }

	public FileSelectorFolderViewModel ImageFolderViewModel { get; private set; }

	public FileSelectorFolderViewModel SoundFolderViewModel { get; private set; }

	public static string SecretDirectory => Path.Combine(Helpers.LocalAppDataDirectory, "engine", "credits");

	public FileSelectorFolderViewModel SecretImageFolderViewModel
	{
		get
		{
			if (!TerminalFileSelector.SecretWordEntered)
			{
				X3Log.DebugLog.Assert(condition: false, "Should only get this property if SecretWordEntered");
			}
			if (_secretImageFolderViewModel != null)
			{
				return _secretImageFolderViewModel;
			}
			_secretImageFolderViewModel = new FileSelectorFolderViewModel("Credits");
			if (TerminalFileSelector.SecretWordEntered && Directory.Exists(SecretDirectory))
			{
				AddFilesAndFoldersRecursively(_secretImageFolderViewModel, SecretDirectory, new Dictionary<string, string>(), ".rgf", FileSelectorFileType.Image);
			}
			return _secretImageFolderViewModel;
		}
	}

	public void OnImportsSatisfied()
	{
		ImageFolderViewModel = new FileSelectorFolderViewModel(Blocks.LEGOImagesFolderName);
		SoundFolderViewModel = new FileSelectorFolderViewModel(Blocks.LEGOSoundsFolderName);
		string path = Client.AbsolutizePath(Pseudopaths.BrickResourcesDirectory);
		Dictionary<string, string> categoryLocalizationDictionary = PopulateCategoryDictionary(Path.Combine(path, "Images", "strings"));
		Dictionary<string, string> categoryLocalizationDictionary2 = PopulateCategoryDictionary(Path.Combine(path, "Sounds", "strings"));
		AddFilesAndFoldersRecursively(ImageFolderViewModel, Path.Combine(path, "Images", "files"), categoryLocalizationDictionary, ".rgf", FileSelectorFileType.Image);
		AddFilesAndFoldersRecursively(SoundFolderViewModel, Path.Combine(path, "Sounds", "files"), categoryLocalizationDictionary2, ".rsf", FileSelectorFileType.Sound);
	}

	private Dictionary<string, string> PopulateCategoryDictionary(string pathToStringsDirectory)
	{
		string path = Path.Combine(pathToStringsDirectory, X3Editor.LanguageString);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list = (Directory.Exists(path) ? Directory.EnumerateFiles(path).ToList() : new List<string>());
		if (list.Contains("LEGOCategories.xml"))
		{
			list.Remove("LEGOCategories.xml");
			list.Insert(0, "LEGOCategories.xml");
		}
		foreach (string item in list)
		{
			try
			{
				using Stream stream = Client.OpenRead(item);
				XDocument xDocument = XDocument.Load(stream);
				IEnumerable<XElement> enumerable = xDocument.Element("Categories").Elements("Category");
				foreach (XElement item2 in enumerable)
				{
					string text = (string)item2.Attribute("Name");
					string value = (string)item2.Attribute("DisplayName");
					if (text != null && !dictionary.ContainsKey(text))
					{
						dictionary[text] = value;
					}
				}
			}
			catch (Exception exception)
			{
				X3Log.DebugLog.ReportError(exception, "Error in PopulateCategoryDictionary for file: " + item);
			}
		}
		return dictionary;
	}

	private void AddFilesAndFoldersRecursively(FileSelectorFolderViewModel folderVM, string path, Dictionary<string, string> categoryLocalizationDictionary, string extension, FileSelectorFileType fileSelectorType)
	{
		IEnumerable<string> enumerable = Directory.EnumerateDirectories(path);
		foreach (string item in enumerable)
		{
			string fileName = Path.GetFileName(item);
			string folderDisplayName = fileName;
			if (categoryLocalizationDictionary.ContainsKey(fileName))
			{
				string text = categoryLocalizationDictionary[fileName];
				if (!string.IsNullOrEmpty(text))
				{
					folderDisplayName = text;
				}
			}
			FileSelectorFolderViewModel fileSelectorFolderViewModel = new FileSelectorFolderViewModel(folderDisplayName);
			folderVM.Folders.Add(fileSelectorFolderViewModel);
			AddFilesAndFoldersRecursively(fileSelectorFolderViewModel, item, categoryLocalizationDictionary, extension, fileSelectorType);
		}
		IEnumerable<string> enumerable2 = from a in Directory.EnumerateFiles(path)
			where Path.GetExtension(a) == extension
			select a;
		foreach (string item2 in enumerable2)
		{
			folderVM.Files.Add(new FileSelectorFileViewModel(Path.GetFileNameWithoutExtension(item2), fileSelectorType, item2));
		}
	}
}

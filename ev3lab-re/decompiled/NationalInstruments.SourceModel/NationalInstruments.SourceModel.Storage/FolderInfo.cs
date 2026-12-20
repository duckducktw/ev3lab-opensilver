using System;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows.Media;

namespace NationalInstruments.SourceModel.Storage;

public class FolderInfo
{
	private string _currentFolderPath;

	internal static ImageSource FolderImage { get; set; }

	internal static ImageSource FileImage { get; set; }

	public string FolderName { get; set; }

	public string FilePattern { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "We are suppressing any folder we cannot access for any reason")]
	public string FolderPath
	{
		get
		{
			return _currentFolderPath;
		}
		set
		{
			_currentFolderPath = value;
			FolderName = Path.GetFileName(_currentFolderPath);
			MatchingFolderItems.Clear();
			foreach (string item in Directory.EnumerateDirectories(_currentFolderPath))
			{
				try
				{
					Directory.EnumerateDirectories(item);
					MatchingFolderItems.Add(new FolderItemInfo(Path.GetFileName(item), isFile: false));
				}
				catch (Exception)
				{
				}
			}
			if (string.IsNullOrEmpty(FilePattern))
			{
				return;
			}
			foreach (string item2 in Directory.EnumerateFiles(_currentFolderPath, FilePattern))
			{
				try
				{
					File.GetLastAccessTime(item2);
					MatchingFolderItems.Add(new FolderItemInfo(Path.GetFileName(item2), isFile: true));
				}
				catch (Exception)
				{
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Globalization", "CA1302:DoNotHardcodeLocaleSpecificStrings", MessageId = "My Documents", Justification = "We are hiding the real path")]
	public string AliasFolderPath
	{
		get
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			string text = _currentFolderPath.Substring(folderPath.Length);
			return "My Documents" + text;
		}
	}

	public ObservableCollection<FolderItemInfo> MatchingFolderItems { get; private set; }

	public FolderInfo(string folderPath, string filePattern)
	{
		MatchingFolderItems = new ObservableCollection<FolderItemInfo>();
		FilePattern = filePattern;
		FolderPath = folderPath;
		if (FolderImage == null)
		{
			FolderImage = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Resources/FolderOpen_16x16.png");
			FileImage = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Resources/Document_16x16.png");
		}
	}
}

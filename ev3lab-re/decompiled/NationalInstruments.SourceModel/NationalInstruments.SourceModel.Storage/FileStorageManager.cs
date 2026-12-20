using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Security;
using System.Windows.Controls;
using System.Windows.Threading;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Storage;

public class FileStorageManager : StorageManager
{
	public static string LastDefaultInitialDirectory
	{
		get
		{
			return PreferencesHelper.GetPreference(typeof(FileStorageManager), "DefaultInitialDirectory", string.Empty);
		}
		set
		{
			PreferencesHelper.SetPreference(typeof(FileStorageManager), "DefaultInitialDirectory", value);
		}
	}

	public static string DefaultInitialDirectory
	{
		get
		{
			if (!string.IsNullOrEmpty(LastDefaultInitialDirectory) && Directory.Exists(LastDefaultInitialDirectory))
			{
				return LastDefaultInitialDirectory;
			}
			try
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.Personal);
			}
			catch (SecurityException)
			{
				return string.Empty;
			}
		}
	}

	public override bool SupportsFileBrowsing => true;

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Stream OpenWriteStream(string filePath)
	{
		string directoryName = Path.GetDirectoryName(filePath);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		PlatformDirectory.SetCurrentDirectory(directoryName);
		return new FileStream(filePath, FileMode.Create);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Stream OpenReadStream(string filePath)
	{
		return new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
	}

	public override StoragePathValidationResult ValidateStoragePath(string storagePath)
	{
		if (string.IsNullOrEmpty(storagePath) || storagePath.IndexOfAny(Path.GetInvalidPathChars()) > -1)
		{
			return StoragePathValidationResult.InvalidPath;
		}
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
		if (Path.IsPathRooted(storagePath))
		{
			if (!storagePath.StartsWith(folderPath, StringComparison.OrdinalIgnoreCase))
			{
				return StoragePathValidationResult.InvalidLocation;
			}
			if (storagePath.Length > 260)
			{
				return StoragePathValidationResult.PathTooLong;
			}
			if (!CanSeeLocation(this, Path.GetDirectoryName(storagePath)))
			{
				return StoragePathValidationResult.InvalidLocation;
			}
		}
		else if (Path.Combine(GetCurrentDirectory(), storagePath).Length > 260)
		{
			return StoragePathValidationResult.PathTooLong;
		}
		return StoragePathValidationResult.NoError;
	}

	public override void InitializeStorage(Dispatcher dispatcher, Action<Exception> initializeComplete)
	{
		if (dispatcher == null)
		{
			initializeComplete(null);
			return;
		}
		object[] array = new object[1];
		dispatcher.BeginInvoke((Delegate)initializeComplete, array);
	}

	public override string CreateRelativeStoragePath(string fullStoragePath)
	{
		if (string.IsNullOrEmpty(fullStoragePath))
		{
			return string.Empty;
		}
		string text = string.Empty;
		if (!string.IsNullOrEmpty(Project.StoragePath))
		{
			text = Path.GetDirectoryName(Project.StoragePath);
		}
		char[] separator = new char[1] { Path.DirectorySeparatorChar };
		string fileName = Path.GetFileName(fullStoragePath);
		string directoryName = Path.GetDirectoryName(fullStoragePath);
		string[] array = text.Split(separator);
		string[] array2 = directoryName.Split(separator);
		if (string.IsNullOrEmpty(text))
		{
			return fileName;
		}
		if (!Path.IsPathRooted(directoryName))
		{
			return fullStoragePath;
		}
		int i;
		for (i = 0; i < array.GetLength(0) && i < array2.GetLength(0) && string.Compare(array[i], array2[i], StringComparison.OrdinalIgnoreCase) == 0; i++)
		{
		}
		if (i == 0)
		{
			return fullStoragePath;
		}
		if (i == array2.GetLength(0))
		{
			return fileName;
		}
		string text2 = string.Empty;
		for (int j = i; j < array.GetLength(0); j++)
		{
			text2 += Path.Combine(text2, "..");
		}
		for (int k = i; k < array2.GetLength(0); k++)
		{
			text2 = Path.Combine(text2, array2[k]);
		}
		return Path.Combine(text2, fileName);
	}

	public override string ResolveLocation(string fullStoragePath, string relativePath)
	{
		if (string.IsNullOrEmpty(Project.StoragePath) || string.IsNullOrEmpty(relativePath))
		{
			return fullStoragePath;
		}
		string text = Path.Combine(Path.GetDirectoryName(Project.StoragePath), relativePath);
		if (File.Exists(text))
		{
			return text;
		}
		return fullStoragePath;
	}

	public override string MakeFullStoragePath(string storagePath)
	{
		if (string.IsNullOrEmpty(storagePath))
		{
			return string.Empty;
		}
		if (Path.IsPathRooted(storagePath))
		{
			return storagePath;
		}
		if (Project == null || string.IsNullOrEmpty(Project.StoragePath))
		{
			return Path.Combine(DefaultInitialDirectory, storagePath);
		}
		return Path.Combine(Path.GetDirectoryName(Project.StoragePath), storagePath);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void FinishPromptForStorageName(bool? success, Dispatcher dispatcher, PromptForStorageNameComplete promptComplete, List<FileStreamInfo> fileInfoList)
	{
		if (!success.HasValue || !success.Value)
		{
			if (dispatcher != null)
			{
				dispatcher.BeginInvoke((Action)(() =>
				{
					promptComplete(null, null);
				}));
			}
			else
			{
				promptComplete(null, null);
			}
		}
		else if (dispatcher != null)
		{
			dispatcher.BeginInvoke((Action)(() =>
			{
				promptComplete(fileInfoList, null);
			}));
		}
		else
		{
			promptComplete(fileInfoList, null);
		}
	}

	public override void PromptForStorageName(PromptForStorageNameOptions options, Dispatcher dispatcher, PromptForStorageNameComplete promptComplete)
	{
		bool? success = default;
		ref bool? reference = ref success;
		reference = false;
		List<FileStreamInfo> fileInfoList = new List<FileStreamInfo>();
		if (options.PromptForOpen)
		{
			if (options.AllowImport)
			{
				ShowStandardOpenDialog(options, dispatcher, promptComplete);
				return;
			}
			MyDocumentsOpenFileDialog dialog = new MyDocumentsOpenFileDialog
			{
				Multiselect = options.MultiSelect
			};
			if (!string.IsNullOrEmpty(options.InitialDirectory))
			{
				dialog.InitialDirectory = options.InitialDirectory;
			}
			if (string.IsNullOrEmpty(options.Pattern))
			{
				dialog.Filter = "All Files|*.*";
			}
			else
			{
				dialog.Filter = options.Pattern;
			}
			if (!string.IsNullOrEmpty(options.Title))
			{
				dialog.Title = options.Title;
			}
			dialog.ShowModal(Host.GetExportedValue<IUserInterface>().ActiveRootVisual, (BaseWindow w, object _) =>
			{
				ref bool? reference2 = ref success;
				reference2 = !dialog.Canceled;
				if (success.HasValue && success.Value)
				{
					if (options.OpenStream)
					{
						foreach (string file in dialog.Files)
						{
							Stream fileStream = OpenReadStream(file);
							fileInfoList.Add(new FileStreamInfo(file, GetFileName(file), fileStream));
						}
					}
					else
					{
						foreach (string file2 in dialog.Files)
						{
							fileInfoList.Add(new FileStreamInfo(file2, GetFileName(file2), null));
						}
					}
				}
				FinishPromptForStorageName(success, dispatcher, promptComplete, fileInfoList);
			}, null);
			return;
		}
		MyDocumentsSaveFileDialog dialog2 = new MyDocumentsSaveFileDialog();
		if (string.IsNullOrEmpty(options.Pattern))
		{
			dialog2.Filter = "All Files|*.*";
		}
		else
		{
			dialog2.Filter = options.Pattern;
		}
		if (!string.IsNullOrEmpty(options.InitialDirectory))
		{
			dialog2.InitialDirectory = options.InitialDirectory;
		}
		if (!string.IsNullOrEmpty(options.Title))
		{
			dialog2.Title = options.Title;
		}
		dialog2.ShowModal(Host.GetExportedValue<IUserInterface>().ActiveRootVisual, (BaseWindow w, object _) =>
		{
			ref bool? reference2 = ref success;
			reference2 = !dialog2.Canceled;
			if (success.HasValue && success.Value)
			{
				if (options.OpenStream)
				{
					Stream fileStream = OpenWriteStream(dialog2.FullFileName);
					fileInfoList.Add(new FileStreamInfo(dialog2.FullFileName, GetFileName(dialog2.FullFileName), fileStream));
				}
				else
				{
					fileInfoList.Add(new FileStreamInfo(dialog2.FullFileName, GetFileName(dialog2.FullFileName), null));
				}
			}
			FinishPromptForStorageName(success, dispatcher, promptComplete, fileInfoList);
		}, null);
	}

	private void ShowStandardOpenDialog(PromptForStorageNameOptions options, Dispatcher dispatcher, PromptForStorageNameComplete promptComplete)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		OpenFileDialog val = new OpenFileDialog();
		val.Multiselect = options.MultiSelect;
		OpenFileDialog val2 = val;
		if (string.IsNullOrEmpty(options.Pattern))
		{
			val2.Filter = "All Files|*.*";
		}
		else
		{
			val2.Filter = options.Pattern;
		}
		if (val2.ShowDialog() == false)
		{
			if (dispatcher != null)
			{
				dispatcher.BeginInvoke((Action)(() =>
				{
					promptComplete(null, null);
				}));
			}
			else
			{
				promptComplete(null, null);
			}
			return;
		}
		List<FileStreamInfo> fileInfoList = new List<FileStreamInfo>();
		if (options.OpenStream)
		{
			foreach (FileInfo file in val2.Files)
			{
				string text = string.Empty;
				string text2 = string.Empty;
				if (options.TargetStorageManager == null || options.TargetStorageManager.StorageType == StorageType)
				{
					try
					{
						text = file.DirectoryName;
					}
					catch (SecurityException)
					{
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
					text2 = Path.Combine(text, file.Name);
					if (!text2.StartsWith(folderPath, StringComparison.OrdinalIgnoreCase))
					{
						text2 = string.Empty;
					}
				}
				fileInfoList.Add(new FileStreamInfo(text2, file.Name, file.OpenRead()));
			}
			if (dispatcher != null)
			{
				dispatcher.BeginInvoke((Action)(() =>
				{
					promptComplete(fileInfoList, null);
				}));
			}
			else
			{
				promptComplete(fileInfoList, null);
			}
			return;
		}
		throw new InvalidOperationException();
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Exception is passed to caller through parameter")]
	protected override void InternalOpenReadStream(string name, OpenStreamComplete openComplete)
	{
		try
		{
			Stream stream = OpenReadStream(name);
			openComplete(stream, null);
		}
		catch (Exception errorInfo)
		{
			openComplete(null, errorInfo);
		}
	}

	public override Stream BeginSave(Element forWho, string name)
	{
		try
		{
			return OpenWriteStream(name);
		}
		catch (UnauthorizedAccessException)
		{
			return null;
		}
	}

	public override void EndSave(Stream saveStream, Dispatcher dispatcher, SaveComplete saveComplete, SaveComplete commitComplete)
	{
		saveStream?.Dispose();
		bool flag = saveStream != null;
		if (saveComplete != null)
		{
			if (dispatcher != null)
			{
				dispatcher.BeginInvoke((Delegate)saveComplete, new object[2] { flag, null });
			}
			else
			{
				saveComplete(flag, null);
			}
		}
		if (commitComplete != null)
		{
			if (dispatcher != null)
			{
				dispatcher.BeginInvoke((Delegate)commitComplete, new object[2] { flag, null });
			}
			else
			{
				commitComplete(flag, null);
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Any error is an error")]
	public override void DeleteProjectItem(Envoy item, Dispatcher dispatcher, SaveComplete deleteComplete)
	{
		if (item is SourceFileReference sourceFileReference)
		{
			try
			{
				File.Delete(sourceFileReference.StoragePath);
			}
			catch (Exception)
			{
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Any error is an error")]
	public override bool CanSeeLocation(IStorageManager storageManager, string storagePath)
	{
		if (storageManager == null || storageManager.StorageType == StorageType)
		{
			if (storagePath.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Personal), StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public string GetCurrentDirectory()
	{
		return DefaultInitialDirectory;
	}

	public override string GetDirectory(string path)
	{
		if (CanSeeLocation(this, path))
		{
			return Path.GetDirectoryName(path);
		}
		return string.Empty;
	}

	public override string GetFileName(string storagePath)
	{
		return Path.GetFileName(storagePath);
	}

	public override bool FileExists(string fileName, string relativePathRoot)
	{
		if (!Path.IsPathRooted(fileName))
		{
			fileName = (string.IsNullOrEmpty(relativePathRoot) ? Path.Combine(GetCurrentDirectory(), fileName) : Path.Combine(relativePathRoot, fileName));
		}
		return File.Exists(fileName);
	}
}

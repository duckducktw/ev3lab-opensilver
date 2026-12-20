using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows.Threading;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Storage;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.LauncherClient;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class LocalStorageManager : StorageManager
{
	[Import]
	public IClient Client { get; set; }

	public override bool SupportsFileBrowsing => true;

	public override StoragePathValidationResult ValidateStoragePath(string storagePath)
	{
		if (string.IsNullOrEmpty(storagePath) || storagePath.IndexOfAny(Path.GetInvalidPathChars()) > -1)
		{
			return StoragePathValidationResult.InvalidPath;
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

	public override void HandleError(string caption, Exception error)
	{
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
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), storagePath);
		}
		return Path.Combine(Path.GetDirectoryName(Project.StoragePath), storagePath);
	}

	public override void PromptForStorageName(PromptForStorageNameOptions options, Dispatcher dispatcher, PromptForStorageNameComplete promptComplete)
	{
		X3Log.DebugLog.Assert(condition: false, " Unexpected call to LocalStorageManager.PromptForStorageName");
	}

	private Stream OpenReadStream(string filePath)
	{
		string path = Client.AbsolutizePath(filePath);
		if (OperatingSystem.IsBrowser() && path != null)
		{
			path = path.Replace('\\', '/');
		}
		if (File.Exists(path))
		{
			return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		Console.WriteLine($"[LSM] OpenReadStream missing: raw='{filePath}' abs='{path}'");
		return null;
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

	public override Stream BeginSave(Element forWho, string name)
	{
		try
		{
			return OpenWriteStream(Client.AbsolutizePath(name));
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

	private static void CallSaveComplete(Dispatcher dispatcher, SaveComplete saveComplete, Exception e, bool cancelled)
	{
		bool flag = e == null && !cancelled;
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
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Any error is an error")]
	public override void DeleteProjectItem(Envoy item, Dispatcher dispatcher, SaveComplete deleteComplete)
	{
		try
		{
			if (item is SourceFileReference sourceFileReference)
			{
				string path = Client.AbsolutizePath(sourceFileReference.FullStoragePath);
				File.Delete(path);
				CallSaveComplete(dispatcher, deleteComplete, null, cancelled: false);
			}
		}
		catch (Exception e)
		{
			CallSaveComplete(dispatcher, deleteComplete, e, cancelled: false);
		}
	}

	public override bool CanSeeLocation(IStorageManager storageManager, string storagePath)
	{
		return true;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public string GetCurrentDirectory()
	{
		return Environment.GetFolderPath(Environment.SpecialFolder.Personal);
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
		X3Log.DebugLog.Assert(condition: false, " FileExists. What should happen here?");
		if (!Path.IsPathRooted(fileName))
		{
			fileName = (string.IsNullOrEmpty(relativePathRoot) ? Path.Combine(GetCurrentDirectory(), fileName) : Path.Combine(relativePathRoot, fileName));
		}
		return File.Exists(fileName);
	}
}

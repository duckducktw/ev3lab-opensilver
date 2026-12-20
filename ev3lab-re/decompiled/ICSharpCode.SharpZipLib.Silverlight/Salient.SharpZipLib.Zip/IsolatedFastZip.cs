using System;
using System.Collections;
using System.IO;
using System.IO.IsolatedStorage;
using ICSharpCode.SharpZipLib.Silverlight.Core;
using ICSharpCode.SharpZipLib.Silverlight.Zip;
using Salient.SharpZipLib.Core;

namespace Salient.SharpZipLib.Zip;

public class IsolatedFastZip
{
	public enum Overwrite
	{
		Prompt,
		Never,
		Always
	}

	public delegate bool ConfirmOverwriteDelegate(string fileName);

	private bool continueRunning_;

	private byte[] buffer_;

	private ZipOutputStream outputStream_;

	private IsolatedZipFile zipFile_;

	private string sourceDirectory_;

	private NameFilter fileFilter_;

	private NameFilter directoryFilter_;

	private Overwrite overwrite_;

	private ConfirmOverwriteDelegate confirmDelegate_;

	private bool restoreDateTimeOnExtract_;

	private bool restoreAttributesOnExtract_;

	private bool createEmptyDirectories_;

	private FastZipEvents events_;

	private IEntryFactory entryFactory_ = new IsolatedZipEntryFactory();

	private INameTransform extractNameTransform_;

	private UseZip64 useZip64_ = UseZip64.Dynamic;

	private string password_;

	public bool CreateEmptyDirectories
	{
		get
		{
			return createEmptyDirectories_;
		}
		set
		{
			createEmptyDirectories_ = value;
		}
	}

	public string Password
	{
		get
		{
			return password_;
		}
		set
		{
			password_ = value;
		}
	}

	public INameTransform NameTransform
	{
		get
		{
			return entryFactory_.NameTransform;
		}
		set
		{
			entryFactory_.NameTransform = value;
		}
	}

	public IEntryFactory EntryFactory
	{
		get
		{
			return entryFactory_;
		}
		set
		{
			if (value == null)
			{
				entryFactory_ = new IsolatedZipEntryFactory();
			}
			else
			{
				entryFactory_ = value;
			}
		}
	}

	public UseZip64 UseZip64
	{
		get
		{
			return useZip64_;
		}
		set
		{
			useZip64_ = value;
		}
	}

	public bool RestoreDateTimeOnExtract
	{
		get
		{
			return restoreDateTimeOnExtract_;
		}
		set
		{
			restoreDateTimeOnExtract_ = value;
		}
	}

	public bool RestoreAttributesOnExtract
	{
		get
		{
			return restoreAttributesOnExtract_;
		}
		set
		{
			restoreAttributesOnExtract_ = value;
		}
	}

	public IsolatedFastZip()
	{
	}

	public IsolatedFastZip(FastZipEvents events)
	{
		events_ = events;
	}

	public void CreateZip(string zipFileName, string sourceDirectory, bool recurse, string fileFilter, string directoryFilter)
	{
		using IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();
		CreateZip(isolatedStorageFile.CreateFile(zipFileName), sourceDirectory, recurse, fileFilter, directoryFilter);
	}

	public void CreateZip(string zipFileName, string sourceDirectory, bool recurse, string fileFilter)
	{
		using IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();
		CreateZip(isolatedStorageFile.CreateFile(zipFileName), sourceDirectory, recurse, fileFilter, null);
	}

	public void CreateZip(Stream outputStream, string sourceDirectory, bool recurse, string fileFilter, string directoryFilter)
	{
		NameTransform = new ZipNameTransform(sourceDirectory);
		sourceDirectory_ = sourceDirectory;
		using (outputStream_ = new ZipOutputStream(outputStream))
		{
			if (password_ != null)
			{
				outputStream_.Password = password_;
			}
			outputStream_.UseZip64 = UseZip64;
			IsolatedFileSystemScanner isolatedFileSystemScanner = new IsolatedFileSystemScanner(fileFilter, directoryFilter);
			isolatedFileSystemScanner.ProcessFile = (ProcessFileHandler)Delegate.Combine(isolatedFileSystemScanner.ProcessFile, new ProcessFileHandler(ProcessFile));
			if (CreateEmptyDirectories)
			{
				isolatedFileSystemScanner.ProcessDirectory = (ProcessDirectoryHandler)Delegate.Combine(isolatedFileSystemScanner.ProcessDirectory, new ProcessDirectoryHandler(ProcessDirectory));
			}
			if (events_ != null)
			{
				if (events_.FileFailure != null)
				{
					isolatedFileSystemScanner.FileFailure = (FileFailureHandler)Delegate.Combine(isolatedFileSystemScanner.FileFailure, events_.FileFailure);
				}
				if (events_.DirectoryFailure != null)
				{
					isolatedFileSystemScanner.DirectoryFailure = (DirectoryFailureHandler)Delegate.Combine(isolatedFileSystemScanner.DirectoryFailure, events_.DirectoryFailure);
				}
			}
			isolatedFileSystemScanner.Scan(sourceDirectory, recurse);
		}
	}

	public void ExtractZip(string zipFileName, string targetDirectory, string fileFilter)
	{
		ExtractZip(zipFileName, targetDirectory, Overwrite.Always, null, fileFilter, null, restoreDateTimeOnExtract_);
	}

	public void ExtractZip(string zipFileName, string targetDirectory, Overwrite overwrite, ConfirmOverwriteDelegate confirmDelegate, string fileFilter, string directoryFilter, bool restoreDateTime)
	{
		Stream inputStream;
		using (IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication())
		{
			inputStream = isolatedStorageFile.OpenFile(zipFileName, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		ExtractZip(inputStream, targetDirectory, overwrite, confirmDelegate, fileFilter, directoryFilter, restoreDateTime, isStreamOwner: true);
	}

	public void ExtractZip(Stream inputStream, string targetDirectory, Overwrite overwrite, ConfirmOverwriteDelegate confirmDelegate, string fileFilter, string directoryFilter, bool restoreDateTime, bool isStreamOwner)
	{
		if (overwrite == Overwrite.Prompt && confirmDelegate == null)
		{
			throw new ArgumentNullException("confirmDelegate");
		}
		continueRunning_ = true;
		overwrite_ = overwrite;
		confirmDelegate_ = confirmDelegate;
		extractNameTransform_ = new IsolatedNameTransform(targetDirectory);
		fileFilter_ = new NameFilter(fileFilter);
		directoryFilter_ = new NameFilter(directoryFilter);
		restoreDateTimeOnExtract_ = restoreDateTime;
		using (zipFile_ = new IsolatedZipFile(inputStream))
		{
			if (password_ != null)
			{
				zipFile_.Password = password_;
			}
			zipFile_.IsStreamOwner = isStreamOwner;
			IEnumerator enumerator = zipFile_.GetEnumerator();
			while (continueRunning_ && enumerator.MoveNext())
			{
				ZipEntry zipEntry = (ZipEntry)enumerator.Current;
				if (zipEntry.IsFile)
				{
					if (directoryFilter_.IsMatch(Path.GetDirectoryName(zipEntry.Name)) && fileFilter_.IsMatch(zipEntry.Name))
					{
						ExtractEntry(zipEntry);
					}
				}
				else if (zipEntry.IsDirectory && directoryFilter_.IsMatch(zipEntry.Name) && CreateEmptyDirectories)
				{
					ExtractEntry(zipEntry);
				}
			}
		}
	}

	private void ProcessDirectory(object sender, DirectoryEventArgs e)
	{
		if (!e.HasMatchingFiles && CreateEmptyDirectories)
		{
			if (events_ != null)
			{
				events_.OnProcessDirectory(e.Name, e.HasMatchingFiles);
			}
			if (e.ContinueRunning && e.Name != sourceDirectory_)
			{
				ZipEntry entry = entryFactory_.MakeDirectoryEntry(e.Name);
				outputStream_.PutNextEntry(entry);
			}
		}
	}

	private void ProcessFile(object sender, ScanEventArgs e)
	{
		if (events_ != null && events_.ProcessFile != null)
		{
			events_.ProcessFile(sender, e);
		}
		if (!e.ContinueRunning)
		{
			return;
		}
		try
		{
			using IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();
			using IsolatedStorageFileStream stream = isolatedStorageFile.OpenFile(e.Name, FileMode.Open, FileAccess.Read, FileShare.Read);
			ZipEntry entry = entryFactory_.MakeFileEntry(e.Name);
			outputStream_.PutNextEntry(entry);
			AddFileContents(e.Name, stream);
		}
		catch (Exception e2)
		{
			if (events_ != null)
			{
				continueRunning_ = events_.OnFileFailure(e.Name, e2);
				return;
			}
			continueRunning_ = false;
			throw;
		}
	}

	private void AddFileContents(string name, Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (buffer_ == null)
		{
			buffer_ = new byte[4096];
		}
		if (events_ != null && events_.Progress != null)
		{
			StreamUtils.Copy(stream, outputStream_, buffer_, events_.Progress, events_.ProgressInterval, this, name);
		}
		else
		{
			StreamUtils.Copy(stream, outputStream_, buffer_);
		}
		if (events_ != null)
		{
			continueRunning_ = events_.OnCompletedFile(name);
		}
	}

	private void ExtractFileEntry(ZipEntry entry, string targetName)
	{
		bool flag = true;
		using IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication();
		if (overwrite_ != Overwrite.Always && isolatedStorageFile.FileExists(targetName))
		{
			flag = overwrite_ == Overwrite.Prompt && confirmDelegate_ != null && confirmDelegate_(targetName);
		}
		if (!flag)
		{
			return;
		}
		if (events_ != null)
		{
			continueRunning_ = events_.OnProcessFile(entry.Name);
		}
		if (!continueRunning_)
		{
			return;
		}
		try
		{
			using IsolatedStorageFileStream destination = isolatedStorageFile.CreateFile(targetName);
			if (buffer_ == null)
			{
				buffer_ = new byte[4096];
			}
			if (events_ != null && events_.Progress != null)
			{
				StreamUtils.Copy(zipFile_.GetInputStream(entry), destination, buffer_, events_.Progress, events_.ProgressInterval, this, entry.Name, entry.Size);
			}
			else
			{
				StreamUtils.Copy(zipFile_.GetInputStream(entry), destination, buffer_);
			}
			if (events_ != null)
			{
				continueRunning_ = events_.OnCompletedFile(entry.Name);
			}
		}
		catch (Exception e)
		{
			if (events_ != null)
			{
				continueRunning_ = events_.OnFileFailure(targetName, e);
				return;
			}
			continueRunning_ = false;
			throw;
		}
	}

	private void ExtractEntry(ZipEntry entry)
	{
		bool flag = entry.IsCompressionMethodSupported();
		string text = entry.Name;
		using (IsolatedStorageFile isolatedStorageFile = IsolatedStorageFile.GetUserStoreForApplication())
		{
			if (flag)
			{
				if (entry.IsFile)
				{
					text = extractNameTransform_.TransformFile(text);
				}
				else if (entry.IsDirectory)
				{
					text = extractNameTransform_.TransformDirectory(text);
				}
				flag = !string.IsNullOrEmpty(text);
			}
			string text2 = null;
			if (flag)
			{
				text2 = ((!entry.IsDirectory) ? Path.GetDirectoryName(text) : text);
			}
			if (flag && !isolatedStorageFile.DirectoryExists(text2) && (!entry.IsDirectory || CreateEmptyDirectories))
			{
				try
				{
					isolatedStorageFile.CreateDirectory(text2);
				}
				catch (Exception e)
				{
					flag = false;
					if (events_ == null)
					{
						continueRunning_ = false;
						throw;
					}
					if (entry.IsDirectory)
					{
						continueRunning_ = events_.OnDirectoryFailure(text, e);
					}
					else
					{
						continueRunning_ = events_.OnFileFailure(text, e);
					}
				}
			}
		}
		if (flag && entry.IsFile)
		{
			ExtractFileEntry(entry, text);
		}
	}

	private static int MakeExternalAttributes(FileInfo info)
	{
		return (int)info.Attributes;
	}

	private static bool NameIsValid(string name)
	{
		return !string.IsNullOrEmpty(name) && name.IndexOfAny(Path.GetInvalidPathChars()) < 0;
	}
}

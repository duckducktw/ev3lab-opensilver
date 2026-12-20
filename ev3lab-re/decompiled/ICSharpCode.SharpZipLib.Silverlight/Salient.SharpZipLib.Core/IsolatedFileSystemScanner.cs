using System;
using System.IO;
using System.IO.IsolatedStorage;
using ICSharpCode.SharpZipLib.Silverlight.Core;

namespace Salient.SharpZipLib.Core;

public class IsolatedFileSystemScanner
{
	private bool alive_;

	public CompletedFileHandler CompletedFile;

	public DirectoryFailureHandler DirectoryFailure;

	private readonly IScanFilter directoryFilter_;

	public FileFailureHandler FileFailure;

	private readonly IScanFilter fileFilter_;

	public ProcessDirectoryHandler ProcessDirectory;

	public ProcessFileHandler ProcessFile;

	public IsolatedFileSystemScanner(IScanFilter fileFilter, IScanFilter directoryFilter)
	{
		fileFilter_ = fileFilter;
		directoryFilter_ = directoryFilter;
	}

	public IsolatedFileSystemScanner(string fileFilter, string directoryFilter)
	{
		fileFilter_ = new IsolatedPathFilter(fileFilter);
		directoryFilter_ = new IsolatedPathFilter(directoryFilter);
	}

	public IsolatedFileSystemScanner(string filter)
	{
		fileFilter_ = new IsolatedPathFilter(filter);
	}

	public IsolatedFileSystemScanner(IScanFilter fileFilter)
	{
		fileFilter_ = fileFilter;
	}

	public void Scan(string directory, bool recurse)
	{
		alive_ = true;
		ScanDir(directory, recurse);
	}

	private void OnCompleteFile(string file)
	{
		CompletedFileHandler completedFile = CompletedFile;
		if (completedFile != null)
		{
			ScanEventArgs e = new ScanEventArgs(file);
			completedFile(this, e);
			alive_ = e.ContinueRunning;
		}
	}

	private bool OnDirectoryFailure(string directory, Exception e)
	{
		DirectoryFailureHandler directoryFailure = DirectoryFailure;
		bool flag = directoryFailure != null;
		if (flag)
		{
			ScanFailureEventArgs e2 = new ScanFailureEventArgs(directory, e);
			directoryFailure(this, e2);
			alive_ = e2.ContinueRunning;
		}
		return flag;
	}

	private bool OnFileFailure(string file, Exception e)
	{
		FileFailureHandler fileFailure = FileFailure;
		bool flag = fileFailure != null;
		if (flag)
		{
			ScanFailureEventArgs e2 = new ScanFailureEventArgs(file, e);
			FileFailure(this, e2);
			alive_ = e2.ContinueRunning;
		}
		return flag;
	}

	private void OnProcessDirectory(string directory, bool hasMatchingFiles)
	{
		ProcessDirectoryHandler processDirectory = ProcessDirectory;
		if (processDirectory != null)
		{
			DirectoryEventArgs e = new DirectoryEventArgs(directory, hasMatchingFiles);
			processDirectory(this, e);
			alive_ = e.ContinueRunning;
		}
	}

	private void OnProcessFile(string file)
	{
		ProcessFileHandler processFile = ProcessFile;
		if (processFile != null)
		{
			ScanEventArgs e = new ScanEventArgs(file);
			processFile(this, e);
			alive_ = e.ContinueRunning;
		}
	}

	private void ScanDir(string directory, bool recurse)
	{
		IsolatedStorageFile userStoreForApplication = IsolatedStorageFile.GetUserStoreForApplication();
		try
		{
			string[] fileNames = userStoreForApplication.GetFileNames(Path.Combine(directory, "*.*"));
			bool flag = false;
			for (int i = 0; i < fileNames.Length; i++)
			{
				if (!fileFilter_.IsMatch(fileNames[i]))
				{
					fileNames[i] = null;
				}
				else
				{
					flag = true;
				}
			}
			OnProcessDirectory(directory, flag);
			if (alive_ && flag)
			{
				string[] array = fileNames;
				foreach (string text in array)
				{
					try
					{
						if (text != null)
						{
							OnProcessFile(text);
							if (!alive_)
							{
								break;
							}
						}
					}
					catch (Exception e)
					{
						if (!OnFileFailure(text, e))
						{
							throw;
						}
					}
				}
			}
		}
		catch (Exception e)
		{
			if (!OnDirectoryFailure(directory, e))
			{
				throw;
			}
		}
		if (!alive_ || !recurse)
		{
			return;
		}
		try
		{
			string[] fileNames = userStoreForApplication.GetDirectoryNames(Path.Combine(directory, "*"));
			string[] array = fileNames;
			foreach (string text2 in array)
			{
				if (directoryFilter_ == null || directoryFilter_.IsMatch(text2))
				{
					ScanDir(text2, recurse: true);
					if (!alive_)
					{
						break;
					}
				}
			}
		}
		catch (Exception e)
		{
			if (!OnDirectoryFailure(directory, e))
			{
				throw;
			}
		}
	}
}

using System;
using System.IO;

namespace NationalInstruments.Core.Logging.Appenders;

public abstract class FileAppender : TextAppender, IDisposable
{
	private readonly FileMode _fileMode;

	private FileStream _fileStream;

	private TextWriter _fileWriter;

	private readonly object _syncLock = new object();

	protected virtual bool FlushAfterWrite => false;

	public string FileName { get; protected set; }

	protected FileAppender(FileMode fileMode)
	{
		_fileMode = fileMode;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	~FileAppender()
	{
		Dispose(disposing: false);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			CloseFile();
		}
	}

	public sealed override void LineAppended(object sender, LineAppendedEventArgs e)
	{
		lock (_syncLock)
		{
			AcquireFile();
			_fileWriter.WriteLine(Formatter(e));
			if (FlushAfterWrite)
			{
				_fileWriter.Flush();
			}
		}
	}

	private void AcquireFile()
	{
		string currentFileName = GetCurrentFileName();
		if (FileName != currentFileName || _fileWriter == null)
		{
			CloseFile();
			FileName = currentFileName;
			string directoryName = Path.GetDirectoryName(FileName);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			_fileStream = File.Open(FileName, _fileMode, FileAccess.Write, FileShare.Read);
			_fileWriter = new StreamWriter(_fileStream);
		}
	}

	private void CloseFile()
	{
		if (_fileWriter != null)
		{
			_fileWriter.Dispose();
			_fileWriter = null;
			_fileStream.Dispose();
			_fileStream = null;
		}
	}

	protected abstract string GetCurrentFileName();
}

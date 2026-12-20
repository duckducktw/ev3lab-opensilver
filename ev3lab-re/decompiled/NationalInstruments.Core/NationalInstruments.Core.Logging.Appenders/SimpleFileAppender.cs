using System.IO;

namespace NationalInstruments.Core.Logging.Appenders;

public sealed class SimpleFileAppender : FileAppender
{
	private bool _flushAfterWrite;

	protected override bool FlushAfterWrite => _flushAfterWrite;

	public SimpleFileAppender(string fileName)
		: this(fileName, flushAfterWrite: false)
	{
	}

	public SimpleFileAppender(string fileName, bool flushAfterWrite)
		: base(FileMode.Create)
	{
		fileName.VerifyArgumentIsNotNull("fileName");
		FileName = fileName;
		_flushAfterWrite = flushAfterWrite;
	}

	protected override string GetCurrentFileName()
	{
		return FileName;
	}
}

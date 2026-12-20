using System;
using System.Globalization;
using System.IO;

namespace NationalInstruments.Core.Logging.Appenders;

public sealed class RollingFileAppender : FileAppender
{
	private readonly string _fileNamePattern;

	private DateTime _lastPeriod = DateTime.MinValue;

	private Func<DateTime> _getCurrentPeriod;

	public RollingFileAppender(string fileNamePattern)
		: this(fileNamePattern, () => DateTime.Today)
	{
	}

	public RollingFileAppender(string fileNamePattern, Func<DateTime> getCurrentPeriod)
		: base(FileMode.Append)
	{
		fileNamePattern.VerifyArgumentIsNotNull("fileNamePattern");
		getCurrentPeriod.VerifyArgumentIsNotNull("getCurrentPeriod");
		_fileNamePattern = fileNamePattern;
		_getCurrentPeriod = getCurrentPeriod;
	}

	protected override string GetCurrentFileName()
	{
		DateTime dateTime = _getCurrentPeriod();
		if (dateTime != _lastPeriod)
		{
			_lastPeriod = dateTime;
			return string.Format(CultureInfo.InvariantCulture, _fileNamePattern, new object[1] { dateTime });
		}
		return FileName;
	}
}

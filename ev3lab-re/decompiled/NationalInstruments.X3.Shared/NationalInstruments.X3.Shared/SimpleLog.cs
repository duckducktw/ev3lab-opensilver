using System;
using System.Diagnostics;
using System.IO;

namespace NationalInstruments.X3.Shared;

public class SimpleLog : ISimpleLog, IDisposable
{
	private readonly DateTime _startTime;

	private readonly string _filePath;

	private StreamWriter _streamWriter;

	public SimpleLog()
	{
		_filePath = (Helpers.IsDesktop ? CrashPaths.LastDebugLogPathWPF : CrashPaths.LastDebugLogPathSilverlight);
		if (Profiling.IsProfiling && File.Exists(_filePath))
		{
			_filePath = Path.Combine(Path.GetDirectoryName(_filePath), Path.GetFileNameWithoutExtension(_filePath) + "-profiling" + Path.GetExtension(_filePath));
			if (File.Exists(_filePath))
			{
				File.Move(_filePath, Path.Combine(Path.GetDirectoryName(_filePath), string.Concat("ProfilingSLLog", Guid.NewGuid(), Path.GetExtension(_filePath))));
			}
		}
		_startTime = DateTime.Now;
		string directoryName = Path.GetDirectoryName(_filePath);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		_streamWriter = new StreamWriter(_filePath, append: true);
	}

	private void CoreWriteLine(string text)
	{
		TimeSpan timeSpan = DateTime.Now - _startTime;
		string text2 = ((timeSpan.TotalSeconds >= 0.0) ? "+" : string.Empty);
		string text3 = text2 + timeSpan.TotalSeconds.ToString("000.000") + " >> ";
		_streamWriter.Write(text3 + text + Environment.NewLine);
		_streamWriter.Flush();
	}

	public void WriteLine(string message)
	{
		CoreWriteLine(message);
	}

	public void WriteLine(string format, params object[] args)
	{
		WriteLine(string.Format(format, args));
	}

	public void Assert(bool condition, string message)
	{
		if (!condition)
		{
			StackTrace stackTrace = new StackTrace();
			CoreWriteLine("Assertion failed: " + message + Environment.NewLine + "Trace at assertion: " + Environment.NewLine + stackTrace.ToString());
		}
	}

	public void ReportError(Exception exception, string message)
	{
		if (exception != null)
		{
			StackTrace stackTrace = new StackTrace();
			CoreWriteLine("Exception thrown: " + message + Environment.NewLine + "Exception details: " + Environment.NewLine + X3Log.GetStringForException(exception) + Environment.NewLine + "Expanded Stack Trace:" + Environment.NewLine + stackTrace.ToString());
		}
	}

	public void ReportOnNextLaunch()
	{
		Assert(condition: false, "ReportOnNextLaunch");
		try
		{
			File.WriteAllText(CrashPaths.LastRunWasBadPath, string.Empty);
		}
		catch (Exception)
		{
		}
	}

	public void Dispose()
	{
		_streamWriter.Close();
	}
}

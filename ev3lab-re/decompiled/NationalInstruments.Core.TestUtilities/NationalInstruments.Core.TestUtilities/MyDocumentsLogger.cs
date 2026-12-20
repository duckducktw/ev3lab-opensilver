using System;
using System.IO;
using System.Windows;

namespace NationalInstruments.Core.TestUtilities;

public static class MyDocumentsLogger
{
	private static readonly string _logFilename = DateTime.Now.ToString("yyyy_dd_MM.HH_mm_ss") + ".trx";

	public static string GetLogFileRootDirectory()
	{
		string text = string.Empty;
		if (Application.Current.IsRunningOutOfBrowser)
		{
			text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "SLOOBTestLogs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
		}
		return text;
	}

	internal static void WriteLog(string log)
	{
		string path = Path.Combine(GetLogFileRootDirectory(), _logFilename);
		File.AppendAllText(path, log);
	}
}

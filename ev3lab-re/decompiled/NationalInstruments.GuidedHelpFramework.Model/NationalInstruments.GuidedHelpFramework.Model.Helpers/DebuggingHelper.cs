using System;
using System.IO;

namespace NationalInstruments.GuidedHelpFramework.Model.Helpers;

public static class DebuggingHelper
{
	private static int _currentDebugFileNumber;

	public static void WriteMemoryStreamToMyDocs(MemoryStream ms)
	{
		ms.Position = 0L;
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "debug" + _currentDebugFileNumber + ".log");
		using (FileStream fileStream = new FileStream(path, FileMode.Create))
		{
			fileStream.Write(ms.ToArray(), 0, (int)ms.Length);
		}
		ms.Position = 0L;
		_currentDebugFileNumber++;
	}
}

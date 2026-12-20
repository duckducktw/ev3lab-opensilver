using System.Security;
using System.Windows;

namespace NationalInstruments.Core.Restricted;

public static class PlatformClipboard
{
	private static object _data;

	public static bool InternalOnly { get; set; }

	public static void SetText(string text)
	{
		if (ShouldUseInternalClipboard())
		{
			_data = text;
			return;
		}
		try
		{
			Clipboard.SetText(text);
		}
		catch (SecurityException)
		{
			_data = text;
		}
	}

	public static string GetText()
	{
		if (ContainsText())
		{
			if (ShouldUseInternalClipboard())
			{
				return _data as string;
			}
			try
			{
				return Clipboard.GetText();
			}
			catch (SecurityException)
			{
				return _data as string;
			}
		}
		return null;
	}

	public static bool ContainsText()
	{
		if (ShouldUseInternalClipboard())
		{
			if (_data != null)
			{
				return _data is string;
			}
			return false;
		}
		try
		{
			return Clipboard.ContainsText();
		}
		catch (SecurityException)
		{
			return _data != null && _data is string;
		}
	}

	private static bool ShouldUseInternalClipboard()
	{
		// OpenSilver/WASM port: browser clipboard read is async/permission-gated; use in-memory clipboard
		return InternalOnly || System.OperatingSystem.IsBrowser();
	}
}

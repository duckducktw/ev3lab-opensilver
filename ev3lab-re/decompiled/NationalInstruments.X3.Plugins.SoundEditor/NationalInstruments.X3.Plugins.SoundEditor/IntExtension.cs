using System;

namespace NationalInstruments.X3.Plugins.SoundEditor;

internal static class IntExtension
{
	public static string convert16(this int i)
	{
		byte[] bytes = BitConverter.GetBytes(Convert.ToInt16(i));
		string s = "";
		Array.ForEach(bytes, (byte b) =>
		{
			s += asChar(b >> 4);
			s += asChar(b & 0xF);
		});
		return s;
	}

	public static string convert32(this int i)
	{
		byte[] bytes = BitConverter.GetBytes(Convert.ToInt32(i));
		string s = "";
		Array.ForEach(bytes, (byte b) =>
		{
			s += asChar(b >> 4);
			s += asChar(b & 0xF);
		});
		return s;
	}

	private static char asChar(int b)
	{
		if (b < 10)
		{
			return (char)(b + 48);
		}
		return (char)(b - 10 + 65);
	}
}

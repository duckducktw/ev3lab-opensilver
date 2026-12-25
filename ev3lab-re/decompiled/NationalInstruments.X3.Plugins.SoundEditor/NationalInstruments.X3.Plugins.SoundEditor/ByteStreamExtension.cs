namespace NationalInstruments.X3.Plugins.SoundEditor;

public static class ByteStreamExtension
{
	public static string AsString(this byte[] b)
	{
		char[] array = new char[b.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (char)b[i];
		}
		return new string(array);
	}
}

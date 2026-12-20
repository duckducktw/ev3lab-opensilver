using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.Base.View;

public static class X3ViewHelper
{
	public static ImageSource NameToImageSource(string name)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		return (ImageSource)new BitmapImage(NameToUri(name));
	}

	private static string GetNamePlusFolderAndExtension(string name)
	{
		return "Resources/" + name + ".png";
	}

	public static Uri NameToUri(string name)
	{
		return new Uri(GetNamePlusFolderAndExtension(name), UriKind.Relative);
	}

	public static Uri AssemblyLocationAndNameToUri(string assemblyLocation, string name)
	{
		return new Uri(assemblyLocation + GetNamePlusFolderAndExtension(name), UriKind.Relative);
	}

	public static string AppendIfTrue(string baseString, string suffix, bool doAppend)
	{
		return baseString + (doAppend ? suffix : string.Empty);
	}
}

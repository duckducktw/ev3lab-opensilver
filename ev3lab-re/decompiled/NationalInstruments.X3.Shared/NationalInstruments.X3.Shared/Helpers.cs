using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Formatters;
using Newtonsoft.Json;

namespace NationalInstruments.X3.Shared;

public static class Helpers
{
	public static bool IsMac
	{
		get
		{
			if (Environment.OSVersion.Platform != PlatformID.MacOSX)
			{
				return Environment.OSVersion.Platform == PlatformID.Unix;
			}
			return true;
		}
	}

	public static bool IsDesktop => false;

	public static string LocalAppDataDirectory
	{
		get
		{
			string path = ((!IsMac || !IsDesktop) ? Path.Combine(new string[1] { Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) }) : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Library", "Application Support"));
			return Path.Combine(path, "LEGO", "MINDSTORMS EV3");
		}
	}

	public static string IsolatedStoragePathWithoutExtension => Path.Combine(LocalAppDataDirectory, "prefs", IsDesktop ? "prefsLauncher" : "prefs");

	public static bool ShuttingDown { get; set; }

	public static string GetAndEnsurePathToLauncherCommincationFile(string filename)
	{
		string text = Path.Combine(LocalAppDataDirectory, "internal");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, filename);
	}

	public static string GetAndEnsurePathToPrefsFile(string filename)
	{
		string text = Path.Combine(LocalAppDataDirectory, "prefs");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, filename);
	}

	public static JsonSerializer CreateJsonSerializerAutoTypeNameHandling()
	{
		JsonSerializer jsonSerializer = new JsonSerializer();
		jsonSerializer.TypeNameHandling = TypeNameHandling.Auto;
		jsonSerializer.TypeNameAssemblyFormat = FormatterAssemblyStyle.Full;
		return jsonSerializer;
	}

	public static JsonSerializer CreateJsonSerializerFullTypeNameHandling()
	{
		JsonSerializer jsonSerializer = new JsonSerializer();
		jsonSerializer.TypeNameHandling = TypeNameHandling.All;
		jsonSerializer.TypeNameAssemblyFormat = FormatterAssemblyStyle.Full;
		return jsonSerializer;
	}

	public static void ConditionalCatch(Action tryAction, Action<Exception> conditionalCatchAction, Action finallyAction, bool doCatch)
	{
		if (!doCatch)
		{
			try
			{
				tryAction();
				return;
			}
			finally
			{
				finallyAction?.Invoke();
			}
		}
		try
		{
			tryAction();
		}
		catch (Exception obj)
		{
			conditionalCatchAction?.Invoke(obj);
		}
		finally
		{
			finallyAction?.Invoke();
		}
	}

	public static void CrashNested(int numberNests, string message)
	{
		CrashNested(0, numberNests, message);
	}

	private static void CrashNested(int currentNest, int numberNests, string message)
	{
		if (numberNests > currentNest)
		{
			currentNest++;
			CrashNested(currentNest, numberNests, message);
			return;
		}
		throw new Exception(message);
	}

	public static string GetBuildFileVersion()
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		object[] customAttributes = executingAssembly.GetCustomAttributes(typeof(AssemblyFileVersionAttribute), inherit: false);
		string result = null;
		if (customAttributes != null && customAttributes.Length > 0)
		{
			AssemblyFileVersionAttribute assemblyFileVersionAttribute = (AssemblyFileVersionAttribute)customAttributes[0];
			result = assemblyFileVersionAttribute.Version;
		}
		return result;
	}

	public static string GetBuildFileVersionDateRevisionInformation()
	{
		try
		{
			string buildFileVersion = GetBuildFileVersion();
			string[] source = buildFileVersion.Split(new char[1] { '.' });
			string text = source.Skip(2).FirstOrDefault();
			string text2 = source.Skip(3).FirstOrDefault();
			if (text != null && text2 != null)
			{
				int num = 2013 + int.Parse(text.Substring(0, 1));
				string text3 = string.Empty + num + text.Substring(1);
				return text3 + "." + text2;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}
}

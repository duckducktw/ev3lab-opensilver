using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;

namespace NationalInstruments.X3.Shared;

public static class X3Log
{
	private static ISimpleLog _debugLog;

	public static ISimpleLog DebugLog
	{
		get
		{
			if (_debugLog == null)
			{
				throw new InvalidOperationException("Trying to use logging system before it is initialized.");
			}
			return _debugLog;
		}
	}

	public static void Initialize()
	{
		_debugLog = new SimpleLog();
		DebugLog.WriteLine("MINDSTORMS EV3 launched at " + CrashPaths.CurrentTimeString);
		DebugLog.WriteLine("OS Type: " + (Helpers.IsMac ? "Mac" : "Windows"));
		string text = Environment.OSVersion.ToString();
		if (Helpers.IsMac && Helpers.IsDesktop)
		{
			text = "Mono reports the following but it is inaccurate: " + text;
		}
		DebugLog.WriteLine("OS Version: " + text);
		DebugLog.WriteLine("Silverlight version: " + Environment.Version);
		string text2 = "Unknown build information";
		if (Helpers.IsMac && Helpers.IsDesktop)
		{
			DebugLog.WriteLine("MINDSTORMS EV3 assembly file version and drop cannot be determined on Mac Desktop - see Silverlight log for this info.");
			return;
		}
		string buildFileVersion = Helpers.GetBuildFileVersion();
		string buildFileVersionDateRevisionInformation = Helpers.GetBuildFileVersionDateRevisionInformation();
		if (buildFileVersionDateRevisionInformation != null)
		{
			try
			{
				string[] source = buildFileVersionDateRevisionInformation.Split(new char[1] { '.' });
				string text3 = source.First();
				string s = source.Skip(1).First();
				int num = int.Parse(s);
				string text4 = "R1-X3-Dev[GC]";
				if (num >= 10000 && num < 65534)
				{
					num -= 10000;
					text4 = "R1-X3-Deadline[GC]";
				}
				else if (num == 65534)
				{
					text4 = "LocalDeveloperBuild";
				}
				text2 = text4 + "_" + text3 + "." + num;
			}
			catch (Exception)
			{
				text2 = "Exception parsing assemblyFileVersion";
			}
		}
		DebugLog.WriteLine(("MINDSTORMS EV3 assembly file version: " + buildFileVersion) ?? "Unknown version");
		DebugLog.WriteLine("MINDSTORMS EV3 build drop: " + text2);
	}

	public static string GetStringForException(object exceptionObject)
	{
		return GetStringForException(exceptionObject, 0);
	}

	private static string GetStringForException(object exceptionObject, int exceptionLevel)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((exceptionObject != null) ? exceptionObject.ToString() : "exceptionObject is null");
		Exception ex = exceptionObject as Exception;
		if (ex != null)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("Stack trace with ILOffsets:");
			try
			{
				StackTrace stackTrace = new StackTrace(ex);
				StackFrame[] frames = stackTrace.GetFrames();
				foreach (StackFrame stackFrame in frames)
				{
					stringBuilder.Append("   at ");
					stringBuilder.Append(stackFrame.GetMethod().Module.Name);
					stringBuilder.Append(".");
					Type reflectedType = stackFrame.GetMethod().ReflectedType;
					stringBuilder.Append(((object)reflectedType != null) ? reflectedType.Name : "MISSING_ReflectedType_is_null");
					stringBuilder.Append(".");
					stringBuilder.Append(stackFrame.GetMethod().Name);
					stringBuilder.Append("  (IL offset: 0x");
					stringBuilder.Append(stackFrame.GetILOffset().ToString("x"));
					stringBuilder.Append(")");
					stringBuilder.AppendLine();
				}
			}
			catch (Exception)
			{
				stringBuilder.Append(Environment.NewLine + "  EXCEPTION generating Stack trace with ILOffsets:");
			}
		}
		if (ex != null && ex.InnerException != null && ex.InnerException != ex)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("InnerException (level ");
			stringBuilder.Append(exceptionLevel);
			stringBuilder.Append(") details: ");
			stringBuilder.AppendLine();
			stringBuilder.Append(GetStringForException(ex.InnerException, exceptionLevel + 1));
		}
		if (exceptionObject is CompositionException { Errors: not null } ex3 && ex3.Errors.Count != 0)
		{
			foreach (CompositionError error in ex3.Errors)
			{
				stringBuilder.AppendLine();
				stringBuilder.Append("CompositionException Error (level ");
				stringBuilder.Append(exceptionLevel);
				stringBuilder.Append(") details: ");
				stringBuilder.Append(error.Description);
				stringBuilder.AppendLine();
				stringBuilder.Append(GetStringForException(error.Exception, exceptionLevel + 1));
			}
		}
		if (exceptionObject is ReflectionTypeLoadException { LoaderExceptions: not null } ex4 && ex4.LoaderExceptions.Length != 0)
		{
			Exception[] loaderExceptions = ex4.LoaderExceptions;
			foreach (Exception exceptionObject2 in loaderExceptions)
			{
				stringBuilder.AppendLine();
				stringBuilder.Append("LoaderException Error (level ");
				stringBuilder.Append(exceptionLevel);
				stringBuilder.Append(") details: ");
				stringBuilder.AppendLine();
				stringBuilder.Append(GetStringForException(exceptionObject2, exceptionLevel + 1));
			}
		}
		return stringBuilder.ToString();
	}
}

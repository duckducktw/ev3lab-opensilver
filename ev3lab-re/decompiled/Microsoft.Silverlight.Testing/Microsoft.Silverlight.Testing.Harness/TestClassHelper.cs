using System.Collections.Generic;
using System.Globalization;
using Microsoft.Silverlight.Testing.Properties;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public static class TestClassHelper
{
	private static bool _hasWarned;

	public static void FilterTestsToRun(IList<ITestClass> classes, ICollection<string> classesToRun)
	{
		if (classesToRun == null || classesToRun.Count <= 0)
		{
			return;
		}
		List<ITestClass> list = new List<ITestClass>(classesToRun.Count);
		foreach (ITestClass @class in classes)
		{
			if (classesToRun.Contains(@class.Name))
			{
				list.Add(@class);
			}
		}
		classes.Replace(list);
	}

	public static void FilterExclusiveClasses(IList<ITestClass> classes, LogMessageWriter logWriter)
	{
		if (!TestAssemblyHelper.HasExclusiveClasses(classes))
		{
			return;
		}
		if (logWriter != null && !_hasWarned)
		{
			logWriter.Warning(UnitTestMessage.TestClassHelper_ExclusiveClassesInUse);
			_hasWarned = true;
		}
		List<ITestClass> list = new List<ITestClass>();
		foreach (ITestClass @class in classes)
		{
			if (ReflectionUtility.HasAttribute(@class.Type, typeof(ExclusiveAttribute)))
			{
				list.Add(@class);
			}
		}
		classes.Replace(list);
	}

	public static void FilterByFilterClassParameter(IDictionary<string, string> parameters, IList<ITestClass> classes)
	{
		if (parameters == null || !parameters.ContainsKey("p:filterclass"))
		{
			return;
		}
		string text = parameters["p:filterclass"];
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		text = text.ToLower(CultureInfo.InvariantCulture);
		List<ITestClass> list = new List<ITestClass>();
		foreach (ITestClass @class in classes)
		{
			if (@class.Name.ToLower(CultureInfo.InvariantCulture).IndexOf(text) >= 0)
			{
				list.Add(@class);
			}
		}
		classes.Replace(list);
	}
}

using System.Collections.Generic;
using Microsoft.Silverlight.Testing.Properties;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public static class TestMethodHelper
{
	private static bool _hasWarned;

	public static bool HasExclusiveMethods(ICollection<ITestMethod> methods)
	{
		foreach (ITestMethod method in methods)
		{
			if (ReflectionUtility.HasAttribute(method, typeof(ExclusiveAttribute)))
			{
				return true;
			}
		}
		return false;
	}

	public static void FilterExclusiveMethods(IList<ITestMethod> methods, LogMessageWriter logWriter)
	{
		if (!HasExclusiveMethods(methods))
		{
			return;
		}
		if (logWriter != null && !_hasWarned)
		{
			logWriter.Warning(UnitTestMessage.TestMethodHelper_ExclusiveMethodsInUse);
			_hasWarned = true;
		}
		List<ITestMethod> list = new List<ITestMethod>();
		foreach (ITestMethod method in methods)
		{
			if (ReflectionUtility.HasAttribute(method, typeof(ExclusiveAttribute)))
			{
				list.Add(method);
			}
		}
		methods.Replace(list);
	}
}

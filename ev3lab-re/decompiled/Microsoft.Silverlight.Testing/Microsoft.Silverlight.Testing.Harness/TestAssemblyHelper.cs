using System.Collections.Generic;
using System.Linq;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public static class TestAssemblyHelper
{
	public static bool HasExclusiveClasses(IList<ITestClass> classes)
	{
		foreach (ITestClass @class in classes)
		{
			if (ReflectionUtility.HasAttribute(@class.Type, typeof(ExclusiveAttribute)))
			{
				return true;
			}
		}
		return false;
	}

	public static void SortTestClasses(IList<ITestClass> classes)
	{
		classes.Replace(classes.OrderBy((ITestClass a) => a.Name));
	}
}

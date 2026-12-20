using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public static class XamlScopeHelpers
{
	public static string MakeUniqueName(this IXamlScope scope, string baseName)
	{
		return GenerateNames(baseName, scope.ScopedElements.Count()).First((string str) => scope.FindName(str) == null);
	}

	private static IEnumerable<string> GenerateNames(string baseName, int startIndex)
	{
		yield return baseName;
		int salt = startIndex;
		while (true)
		{
			yield return baseName + salt;
			salt++;
		}
	}

	public static int GetNextUniqueValue(this IXamlScope xamlScope, string baseName)
	{
		return xamlScope.ScopedElements.Select((XamlElement scopedElement) => scopedElement.XamlName).GetNextUniqueValue(baseName);
	}
}

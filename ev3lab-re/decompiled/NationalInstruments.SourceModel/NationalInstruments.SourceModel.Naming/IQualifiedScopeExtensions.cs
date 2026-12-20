using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;

namespace NationalInstruments.SourceModel.Naming;

public static class IQualifiedScopeExtensions
{
	public static IEnumerable<IQualifiedScope> GetAncestorScopes(this IQualifiedScope thisScope)
	{
		for (IQualifiedScope parent = thisScope.ParentScope; parent != null; parent = parent.ParentScope)
		{
			yield return parent;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "No")]
	public static bool NameEqual(this IQualifiedScope thisScope, IQualifiedScope otherScope)
	{
		if (thisScope == null || otherScope == null)
		{
			return thisScope == otherScope;
		}
		return thisScope.Name.Equals(otherScope.Name);
	}

	public static IQualifiedScope GetNameEqualAncestorScope(this IQualifiedScope thisScope, IQualifiedScope otherScope)
	{
		if (thisScope.NameEqual(otherScope))
		{
			return thisScope;
		}
		if (thisScope.NameEqual(otherScope.ParentScope))
		{
			return thisScope;
		}
		if (thisScope.ParentScope.NameEqual(otherScope))
		{
			return otherScope;
		}
		if (thisScope.ParentScope.NameEqual(otherScope.ParentScope))
		{
			return thisScope.ParentScope;
		}
		foreach (IQualifiedScope ancestorScope in thisScope.GetAncestorScopes())
		{
			if (ancestorScope.NameEqual(otherScope))
			{
				return otherScope;
			}
		}
		foreach (IQualifiedScope ancestorScope2 in otherScope.GetAncestorScopes())
		{
			if (ancestorScope2.NameEqual(thisScope))
			{
				return thisScope;
			}
		}
		foreach (IQualifiedScope ancestorScope3 in otherScope.GetAncestorScopes())
		{
			foreach (IQualifiedScope ancestorScope4 in thisScope.GetAncestorScopes())
			{
				if (ancestorScope4.NameEqual(ancestorScope3))
				{
					return ancestorScope4;
				}
			}
		}
		return null;
	}

	public static IEnumerable<IQualifiedObject> Resolve(this IQualifiedScope scope, QualifiedName targetName)
	{
		return scope.Resolve(scope.MakeAbsoluteQualifiedName(), targetName);
	}

	public static string GetUniqueName(this IQualifiedScope scope, string baseName)
	{
		return scope.GetUniqueName(baseName, null, StringComparison.Ordinal);
	}

	public static string GetUniqueName(this IEnumerable<IQualifiedScope> scopes, string baseName)
	{
		string text = baseName;
		int num = 2;
		baseName = baseName.TrimEnd(new char[10] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' });
		while (true)
		{
			QualifiedName qualifiedName = new QualifiedName(text);
			if (scopes.All((IQualifiedScope scope) => !scope.Resolve(qualifiedName).Any()))
			{
				break;
			}
			text = baseName + num.ToString(new NumberFormatInfo());
			num++;
		}
		return text;
	}

	public static IEnumerable<IQualifiedScope> GetDescendantScopes(this IQualifiedScope thisScope)
	{
		Stack<IQualifiedScope> scopes = new Stack<IQualifiedScope>();
		foreach (IQualifiedScope childScope in thisScope.ChildScopes)
		{
			scopes.Push(childScope);
		}
		while (scopes.Count > 0)
		{
			IQualifiedScope scope = scopes.Pop();
			yield return scope;
			foreach (IQualifiedScope item in scope.ChildScopes.Reverse())
			{
				scopes.Push(item);
			}
		}
	}

	public static IEnumerable<IQualifiedDependency> GetExternalDependencies(this IQualifiedScope thisScope, QualifiedDependentDepths depths)
	{
		return GetDependencies(thisScope, depths, includeInternal: false);
	}

	public static IEnumerable<IQualifiedDependency> GetAllDependencies(this IQualifiedScope thisScope, QualifiedDependentDepths depths)
	{
		return GetDependencies(thisScope, depths, includeInternal: true);
	}

	public static IEnumerable<IQualifiedObject> GetAllDependencyObjects(this IQualifiedScope thisScope, QualifiedDependentDepths depths)
	{
		HashSet<IQualifiedObject> returnedDependencies = new HashSet<IQualifiedObject>();
		foreach (IQualifiedDependency dependency in GetDependencies(thisScope, depths, includeInternal: true))
		{
			IQualifiedObject q = dependency.QualifiedObjects.FirstOrDefault();
			if (q != null && !returnedDependencies.Contains(q))
			{
				returnedDependencies.Add(q);
				yield return q;
			}
		}
	}

	private static IEnumerable<IQualifiedDependency> GetDependencies(IQualifiedScope thisScope, QualifiedDependentDepths depths, bool includeInternal)
	{
		if (thisScope == null)
		{
			throw new ArgumentNullException("thisDependent");
		}
		if ((depths & QualifiedDependentDepths.This) == QualifiedDependentDepths.This)
		{
			foreach (IQualifiedDependency dependency in thisScope.QualifiedDependencies)
			{
				IEnumerable<IQualifiedObject> resolutions = thisScope.Resolve(dependency.Name);
				Func<IQualifiedObject, bool> predicate = (IQualifiedObject r) => dependency.CanResolve(r);
				IEnumerable<IQualifiedObject> matchedResolutions = resolutions.Where(predicate);
				if (!resolutions.Any() || includeInternal || matchedResolutions.Any((IQualifiedObject r) => r.ParentScope != thisScope))
				{
					yield return dependency;
				}
			}
		}
		if ((depths & QualifiedDependentDepths.Descendants) != QualifiedDependentDepths.Descendants)
		{
			yield break;
		}
		_ = thisScope;
		foreach (IQualifiedScope descendantScope in thisScope.GetDescendantScopes())
		{
			List<IQualifiedScope> localScopes = new List<IQualifiedScope>();
			for (IQualifiedScope currentScope = descendantScope; currentScope != thisScope; currentScope = currentScope.ParentScope)
			{
				localScopes.Add(currentScope);
			}
			localScopes.Add(thisScope);
			foreach (IQualifiedDependency dependency2 in descendantScope.QualifiedDependencies)
			{
				IEnumerable<IQualifiedObject> resolutions2 = thisScope.Resolve(dependency2.Name);
				Func<IQualifiedObject, bool> predicate2 = (IQualifiedObject r) => dependency2.CanResolve(r);
				IEnumerable<IQualifiedObject> matchedResolutions2 = resolutions2.Where(predicate2);
				if (!resolutions2.Any() || includeInternal || matchedResolutions2.Any((IQualifiedObject r) => !localScopes.Contains(r.ParentScope)))
				{
					yield return dependency2;
				}
			}
		}
	}

	public static HashSet<QualifiedName> GetCalleeNames(this IQualifiedScope scope)
	{
		IEnumerable<IQualifiedDependency> externalDependencies = scope.GetExternalDependencies(QualifiedDependentDepths.All);
		HashSet<QualifiedName> hashSet = new HashSet<QualifiedName>();
		foreach (IQualifiedDependency item in externalDependencies)
		{
			QualifiedName qualifiedName = item.Name;
			while (qualifiedName.HasTail)
			{
				qualifiedName = qualifiedName.Tail;
			}
			hashSet.Add(qualifiedName);
		}
		return hashSet;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public static List<string> GetUniqueNames(this IQualifiedScope scope, string baseName, int uniqueCount)
	{
		int nextUniqueValue = scope.GetNextUniqueValue(baseName);
		List<string> list = new List<string>();
		NumberFormatInfo numberFormatInfo = new NumberFormatInfo();
		if (nextUniqueValue == 1)
		{
			list.Add(baseName);
			nextUniqueValue++;
		}
		else
		{
			list.Add(baseName + nextUniqueValue.ToString(numberFormatInfo));
			nextUniqueValue++;
		}
		if (uniqueCount > 0)
		{
			for (int i = 0; i < uniqueCount - 1; i++)
			{
				list.Add(baseName + nextUniqueValue.ToString(numberFormatInfo));
				nextUniqueValue++;
			}
		}
		return list;
	}

	public static int GetNextUniqueValue(this IQualifiedScope scope, string baseName)
	{
		return scope.QualifiedObjects.Select((IQualifiedObject qualifiedObject) => qualifiedObject.Name.Leaf).GetNextUniqueValue(baseName);
	}

	public static int GetNextUniqueValue(this IEnumerable<string> names, string baseName)
	{
		baseName = baseName.TrimEnd(new char[10] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' });
		int num = 0;
		int length = baseName.Length;
		foreach (string name in names)
		{
			if (name.Length < length || !name.StartsWith(baseName, StringComparison.Ordinal))
			{
				continue;
			}
			string text = name.Substring(length, name.Length - length);
			if (!string.IsNullOrEmpty(text))
			{
				int result = 0;
				if (int.TryParse(text, out result) && result > num)
				{
					num = result;
				}
			}
			else
			{
				num++;
			}
		}
		return ++num;
	}
}

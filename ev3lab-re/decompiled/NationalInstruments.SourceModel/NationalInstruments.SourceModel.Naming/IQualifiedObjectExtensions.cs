using System;

namespace NationalInstruments.SourceModel.Naming;

public static class IQualifiedObjectExtensions
{
	public static QualifiedName MakeAbsoluteQualifiedName(this IQualifiedObject qualifiedObject)
	{
		if (qualifiedObject.Name == null)
		{
			throw new InvalidOperationException("cannot make an absolute qualified name to something without a name");
		}
		int num = 0;
		QualifiedName[] array = new QualifiedName[32];
		array[num++] = qualifiedObject.Name;
		for (IQualifiedScope parentScope = qualifiedObject.ParentScope; parentScope != null; parentScope = parentScope.ParentScope)
		{
			array[num++] = parentScope.Name;
		}
		if (num > 1)
		{
			Array.Resize(ref array, num);
			Array.Reverse((Array)array, 0, num);
			return QualifiedName.Join(array);
		}
		return array[0];
	}

	public static QualifiedName MakeRelativeQualifiedName(this IQualifiedObject qualifiedObject, IQualifiedScope scope)
	{
		if (scope == null)
		{
			throw new ArgumentNullException("scope");
		}
		if (qualifiedObject.Name == null)
		{
			throw new InvalidOperationException("cannot make an absolute qualified name to something without a name");
		}
		IQualifiedScope nameEqualAncestorScope = scope.GetNameEqualAncestorScope(qualifiedObject.ParentScope);
		IQualifiedScope parentScope = qualifiedObject.ParentScope;
		int num = 0;
		QualifiedName[] array = new QualifiedName[32];
		array[num++] = qualifiedObject.Name;
		while (!parentScope.NameEqual(nameEqualAncestorScope))
		{
			array[num++] = parentScope.Name;
			parentScope = parentScope.ParentScope;
		}
		Array.Reverse((Array)array, 0, num);
		Array.Resize(ref array, num);
		return QualifiedName.Join(array);
	}
}

using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

public static class QualifiedScopeExtensions
{
	public static HashSet<SourceFile> GetCallers(this Element element)
	{
		SourceFile sourceFile = element.File;
		HashSet<SourceFile> hashSet = new HashSet<SourceFile>();
		if (sourceFile.Parent != null)
		{
			foreach (Element child in sourceFile.Parent.Children)
			{
				if (child is SourceFile { MainDefinition: not null } sourceFile2)
				{
					IQualifiedScope mainDefinition = sourceFile2.MainDefinition;
					IEnumerable<IQualifiedDependency> externalDependencies = mainDefinition.GetExternalDependencies(QualifiedDependentDepths.All);
					if (externalDependencies.Where((IQualifiedDependency d) => object.ReferenceEquals(d.QualifiedObjects.FirstOrDefault(), sourceFile.MainDefinition)).FirstOrDefault() != null)
					{
						hashSet.Add(sourceFile2);
					}
				}
			}
		}
		return hashSet;
	}

	public static HashSet<SourceFile> GetCallees(this IQualifiedScope scope)
	{
		IEnumerable<IQualifiedDependency> externalDependencies = scope.GetExternalDependencies(QualifiedDependentDepths.All);
		HashSet<SourceFile> hashSet = new HashSet<SourceFile>();
		foreach (IQualifiedDependency item in externalDependencies)
		{
			if (item.QualifiedObjects.FirstOrDefault() is Content content)
			{
				hashSet.Add(content.File);
			}
		}
		return hashSet;
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Naming;

public interface IQualifiedScope : IQualifiedObject
{
	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Partial", Justification = "TODO")]
	bool Partial { get; set; }

	IEnumerable<IQualifiedScope> ChildScopes { get; }

	IEnumerable<IQualifiedObject> QualifiedObjects { get; }

	IEnumerable<IQualifiedDependency> QualifiedDependencies { get; }

	IEnumerable<IQualifiedObject> Resolve(QualifiedName targetScopeName, QualifiedName targetName);

	IEnumerable<IQualifiedDependency> GetDependencySources(IQualifiedObject target);

	IEnumerable<IQualifiedObject> GetDependencyTargets(IQualifiedDependency source);

	string GetUniqueName(string baseName, Func<string, string> transform, StringComparison comparison);
}

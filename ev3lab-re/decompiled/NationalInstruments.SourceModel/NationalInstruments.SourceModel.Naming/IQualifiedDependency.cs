using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Naming;

public interface IQualifiedDependency : IQualifiedDependent
{
	QualifiedName Name { get; }

	string DependentPropertyName { get; }

	IQualifiedDependent Dependent { get; }

	IEnumerable<IQualifiedObject> QualifiedObjects { get; }

	bool CanResolve(IQualifiedObject addingObject);

	DependencyResolutionResult EvaluateResolve(IQualifiedObject addedObject);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unresolve", Justification = "TODO")]
	void EvaluateUnresolve(IQualifiedObject removedObject, DependencyUnresolveReason reason);

	DependencyResolutionResult EvaluateNameChange(IQualifiedObject renamedObject);

	void EnsureStateFromQualifiedObjects();
}

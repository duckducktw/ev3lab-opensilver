using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Naming;

public interface IQualifiedDependent
{
	IQualifiedScope ParentScope { get; }

	IEnumerable<IQualifiedDependency> Dependencies { get; }
}

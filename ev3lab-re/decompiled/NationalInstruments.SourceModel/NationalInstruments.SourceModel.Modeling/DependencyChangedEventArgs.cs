using System;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

public class DependencyChangedEventArgs : EventArgs
{
	public DependencyChangedReason Reason { get; private set; }

	public IQualifiedDependency Dependency { get; private set; }

	public DependencyChangedEventArgs(DependencyChangedReason reason, IQualifiedDependency dependency)
	{
		Reason = reason;
		Dependency = dependency;
	}
}

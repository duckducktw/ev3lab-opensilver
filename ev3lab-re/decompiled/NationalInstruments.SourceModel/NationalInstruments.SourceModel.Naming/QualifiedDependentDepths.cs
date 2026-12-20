using System;

namespace NationalInstruments.SourceModel.Naming;

[Flags]
public enum QualifiedDependentDepths
{
	This = 1,
	Descendants = 2,
	All = This | Descendants
}

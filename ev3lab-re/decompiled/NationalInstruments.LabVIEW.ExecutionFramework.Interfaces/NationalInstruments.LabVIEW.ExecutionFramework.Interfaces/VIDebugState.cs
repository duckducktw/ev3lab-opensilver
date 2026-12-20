using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

[Flags]
[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
public enum VIDebugState
{
	None = 0,
	IsPaused = 1,
	IsSingleStepping = 2,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "HighLighting", Justification = "TODO")]
	IsExecutionHighLighting = 4,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "HighLighting", Justification = "TODO")]
	IsAsynchronousExecutionHighLighting = 8
}

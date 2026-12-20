using System;

namespace NationalInstruments.Controls.Data.Internal;

[Flags]
internal enum PipelineStepKind
{
	Neutral = 0,
	Source = 1,
	Target = 2,
	SourceOrTarget = Source | Target
}

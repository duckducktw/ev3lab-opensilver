using System;

namespace NationalInstruments.SourceModel.Modeling;

[Flags]
public enum TransactionHints
{
	None = 0,
	Semantic = 1,
	Visual = 2
}

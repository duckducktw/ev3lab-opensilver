using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Persistence;

[Flags]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
public enum WireableAttributes
{
	None = 0,
	AllTerminals = 1,
	ConnectedTerminals = 2
}

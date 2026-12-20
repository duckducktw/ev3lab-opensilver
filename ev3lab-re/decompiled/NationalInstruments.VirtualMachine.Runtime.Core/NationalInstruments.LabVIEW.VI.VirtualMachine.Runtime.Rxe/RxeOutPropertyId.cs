using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;

public enum RxeOutPropertyId
{
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flags", Justification = "TODO")]
	Flags,
	Mode,
	Speed,
	ActualSpeed,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tach", Justification = "TODO")]
	TachCount,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tach", Justification = "TODO")]
	TachLimit,
	RunState,
	TurnRatio,
	RegMode,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "OverLoad", Justification = "TODO")]
	OverLoad,
	RegPValue,
	RegIValue,
	RegDValue,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tach", Justification = "TODO")]
	BlockTachCount,
	RotationCount
}

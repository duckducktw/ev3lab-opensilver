using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations.Rxe;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nxt", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1717:OnlyFlagsEnumsShouldHavePluralNames", Justification = "TODO")]
public enum NxtDataTypes
{
	Void,
	UByte,
	SByte,
	UInt16,
	Int16,
	UInt32,
	Int32,
	Array,
	Struct,
	Mutex,
	Float32
}

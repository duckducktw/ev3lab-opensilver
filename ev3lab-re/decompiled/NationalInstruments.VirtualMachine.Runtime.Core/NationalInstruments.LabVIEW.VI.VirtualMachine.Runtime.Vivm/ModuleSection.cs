using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

[SuppressMessage("Microsoft.Design", "CA1028:EnumStorageShouldBeInt32", Justification = "TODO")]
public enum ModuleSection : byte
{
	None,
	FileHeader,
	TopVISection,
	VISection,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Aliase", Justification = "TODO")]
	VIReentrantAliase,
	SubClump,
	Occurrence,
	Queue,
	VIImportSection,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Dicionary", Justification = "TODO")]
	TypeDicionarySection,
	ConstantDataSection,
	SymbolNameSection
}

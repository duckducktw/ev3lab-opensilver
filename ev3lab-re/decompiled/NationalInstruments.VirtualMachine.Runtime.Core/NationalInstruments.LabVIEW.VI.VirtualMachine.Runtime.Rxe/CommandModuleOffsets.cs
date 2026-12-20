using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Rxe;

[SuppressMessage("Microsoft.Naming", "CA1717:OnlyFlagsEnumsShouldHavePluralNames", Justification = "TODO")]
public enum CommandModuleOffsets
{
	FormatString = 0,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "PRC", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	PRCHandler = 16,
	Tick = 20,
	DataSpaceOffset = 24,
	DopeVectorArrayOffset = 26,
	ProgramStatus = 28,
	Awake = 29,
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flag", Justification = "TODO")]
	ActivateFlag = 30,
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flag", Justification = "TODO")]
	DeactivateFlag = 31,
	FileName = 32,
	MemoryPool = 52
}

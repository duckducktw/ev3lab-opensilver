using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

[SuppressMessage("Microsoft.Design", "CA1028:EnumStorageShouldBeInt32", Justification = "TODO")]
public enum ConditionCode : byte
{
	EqualTo = 0,
	NotEqualTo = 1,
	LessThan = 2,
	GreaterThan = 3,
	LessThanOrEqualTo = 4,
	GreaterThanOrEqualTo = 5,
	EnumMask = 7,
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Flag", Justification = "TODO")]
	BranchIfTrueFlag = 16
}

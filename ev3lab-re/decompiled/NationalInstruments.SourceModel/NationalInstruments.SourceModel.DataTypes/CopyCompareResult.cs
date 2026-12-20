using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.DataTypes;

public enum CopyCompareResult
{
	Identical,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Upcast", Justification = "TODO")]
	UpcastRequired,
	ConversionRequired,
	ClassConflict,
	EnumerationConflict,
	TypeConflict,
	DimensionConflict,
	UnitConflict,
	ClusterElementsConflict,
	FunctionConflict,
	ReferenceConflict,
	NameConflict
}

using System.Diagnostics.CodeAnalysis;

namespace System.Windows;

[Flags]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public enum RelativePositionOfPointToRectangle
{
	None = 0,
	Left = 1,
	Right = 2,
	Top = 4,
	Bottom = 8
}

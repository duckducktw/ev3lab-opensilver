using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.PlatformFramework.Diagnostics.TreeInspectorWindow;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal enum ModelStats
{
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	Tree_Size,
	Children
}

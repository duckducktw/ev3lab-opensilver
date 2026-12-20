using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.PlatformFramework.Diagnostics.TreeInspectorWindow;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal enum VisualStats
{
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	Tree_Size,
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	Noncollapsed_Tree_size,
	Panels,
	Controls,
	Shapes
}

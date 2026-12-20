using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace NationalInstruments.SourceModel.Envoys;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal interface IProvideProjectRibbonContent
{
	IList<Control> CreateRibbonContentForElement(Envoy projectItem);

	IList<Control> CreateRibbonContentForSelection(IList<Envoy> selection);
}

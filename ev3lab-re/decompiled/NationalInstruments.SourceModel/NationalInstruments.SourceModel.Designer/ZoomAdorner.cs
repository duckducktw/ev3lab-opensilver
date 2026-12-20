using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Documents;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ZoomAdorner : Adorner
{
	public ZoomAdorner(UIElement element)
		: base(element)
	{
		((DependencyObject)this).SetValue(UIElement.IsHitTestVisibleProperty, (object)false);
	}
}

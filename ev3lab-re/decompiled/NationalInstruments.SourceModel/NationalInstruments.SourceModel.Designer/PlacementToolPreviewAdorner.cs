using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Documents;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class PlacementToolPreviewAdorner : Adorner
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private PlacementTool _tool;

	protected override int VisualChildrenCount => 0;

	public PlacementToolPreviewAdorner(PlacementTool adornedElement)
		: base((UIElement)(object)adornedElement)
	{
		_tool = adornedElement;
	}

	protected override UIElement GetVisualChild(int index)
	{
		return null;
	}
}

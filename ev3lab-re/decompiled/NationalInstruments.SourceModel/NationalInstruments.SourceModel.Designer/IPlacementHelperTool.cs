using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public interface IPlacementHelperTool
{
	void Initialize(Element associatedElement);

	IDesignerTool ToolHelperSetup(object node, UIElement ui, PlacementTool placementTool);
}

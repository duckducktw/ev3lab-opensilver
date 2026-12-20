using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportMetadata("Key", "ShapeBuilder")]
[Export(typeof(IPlacementHelperTool))]
public class ShapeElement : FrameworkElement, IPlacementHelperTool
{
	public string ShapeType { get; set; }

	public Brush Stroke { get; set; }

	public Brush Fill { get; set; }

	private Element AssociatedElement { get; set; }

	public ShapeElement()
	{
		AssociatedElement = null;
	}

	public IDesignerTool ToolHelperSetup(object node, UIElement ui, PlacementTool placementTool)
	{
		ui.VerifyArgumentIsNotNull<UIElement>("ui");
		placementTool.VerifyArgumentIsNotNull("placementtool");
		return new ShapeBuilderTool((AssociatedElement as XamlElement) ?? (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this) as XamlElement), placementTool);
	}

	public void Initialize(Element associatedElement)
	{
		AssociatedElement = associatedElement;
	}
}

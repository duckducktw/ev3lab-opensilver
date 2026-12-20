using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[ExportMetadata("ModelType", typeof(FrontPanelModelElement))]
[ExportMetadata("CanvasType", typeof(Canvas))]
[ExportMetadata("AdornedType", typeof(RingComboControl))]
[Export(typeof(IPushAdornerFactory))]
public class RingComboAdornerHelperFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		FloatingToolBar floatingToolBar = new FloatingToolBar();
		RingEnumAdorner toolBar = new RingEnumAdorner((FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null));
		floatingToolBar.Orientation = (Orientation)0;
		floatingToolBar.ToolBar = (UIElement)(object)toolBar;
		return new DesignerToolAdorner(adornedElement, (Control)(object)floatingToolBar, Placement.RightOfTopRight);
	}
}

using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[Export(typeof(IPushAdornerFactory))]
[ExportMetadata("ModelType", typeof(ListBoxModelElement))]
[ExportMetadata("AdornedType", typeof(ListBox))]
[ExportMetadata("CanvasType", typeof(FrontPanelCanvas))]
public class ListBoxAdornerHelperFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		FloatingToolBar floatingToolBar = new FloatingToolBar();
		ListBoxAdorner toolBar = new ListBoxAdorner((FrameworkElement)adornedElement);
		floatingToolBar.Orientation = (Orientation)0;
		floatingToolBar.ToolBar = (UIElement)(object)toolBar;
		return new DesignerToolAdorner(adornedElement, (Control)(object)floatingToolBar, Placement.RightOfTopRight);
	}
}

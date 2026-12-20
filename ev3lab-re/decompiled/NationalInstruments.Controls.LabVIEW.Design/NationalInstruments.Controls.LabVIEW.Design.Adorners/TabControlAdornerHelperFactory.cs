using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[ExportMetadata("CanvasType", typeof(FrontPanelCanvas))]
[Export(typeof(IPushAdornerFactory))]
[ExportMetadata("AdornedType", typeof(TabControl))]
[ExportMetadata("ModelType", typeof(TabControlModelElement))]
public class TabControlAdornerHelperFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		FloatingToolBar floatingToolBar = new FloatingToolBar();
		TabControlAdorner toolBar = new TabControlAdorner((FrameworkElement)adornedElement);
		floatingToolBar.Orientation = (Orientation)1;
		floatingToolBar.ToolBar = (UIElement)(object)toolBar;
		return new DesignerToolAdorner(adornedElement, (Control)(object)floatingToolBar, Placement.BelowBottomRight);
	}
}

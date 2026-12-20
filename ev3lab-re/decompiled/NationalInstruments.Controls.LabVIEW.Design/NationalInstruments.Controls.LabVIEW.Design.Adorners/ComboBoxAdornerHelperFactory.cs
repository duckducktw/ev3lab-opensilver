using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[ExportMetadata("ModelType", typeof(ComboBoxModelElement))]
[ExportMetadata("CanvasType", typeof(Panel))]
[ExportMetadata("AdornedType", typeof(ComboBox))]
[Export(typeof(IPushAdornerFactory))]
public class ComboBoxAdornerHelperFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		FloatingToolBar floatingToolBar = new FloatingToolBar();
		ComboBoxAdorner toolBar = new ComboBoxAdorner((FrameworkElement)adornedElement);
		floatingToolBar.Orientation = (Orientation)0;
		floatingToolBar.ToolBar = (UIElement)(object)toolBar;
		return new DesignerToolAdorner(adornedElement, (Control)(object)floatingToolBar, Placement.RightOfTopRight);
	}
}

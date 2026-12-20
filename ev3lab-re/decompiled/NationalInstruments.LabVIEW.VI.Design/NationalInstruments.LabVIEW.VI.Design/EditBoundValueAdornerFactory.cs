using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportMetadata("CanvasType", typeof(FrontPanelCanvas))]
[Export(typeof(IPushAdornerFactory))]
[ExportMetadata("AdornedType", typeof(Control))]
[ExportMetadata("ModelType", typeof(FrontPanelModelElement))]
public class EditBoundValueAdornerFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		FloatingToolBar floatingToolBar = new FloatingToolBar();
		FrontPanelModelElement frontPanelModelElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(FrameworkElement)adornedElement) as FrontPanelModelElement;
		if (frontPanelModelElement.TryGetDefaultDependencyProperty(out var info) && EditBoundValueAdorner.CanEdit(frontPanelModelElement, info.PropertyName))
		{
			EditBoundValueAdorner toolBar = new EditBoundValueAdorner(adornedElement, info.PropertyName);
			floatingToolBar.ToolBar = (UIElement)(object)toolBar;
			return new ControlAdorner(adornedElement, (FrameworkElement)(object)floatingToolBar, Placement.BelowCenter);
		}
		return null;
	}
}

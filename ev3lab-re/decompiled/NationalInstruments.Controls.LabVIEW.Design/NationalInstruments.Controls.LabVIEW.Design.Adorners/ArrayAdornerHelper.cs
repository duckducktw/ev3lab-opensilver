using System.Windows;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class ArrayAdornerHelper : ControlAdorner, IDesignerToolAdorner
{
	public ArrayAdornerHelper(ArrayViewer adornedElement)
		: base((UIElement)(object)adornedElement, (FrameworkElement)(object)CreateArrayAdorner(adornedElement), Placement.LeftOfTopLeft)
	{
	}

	private static ArrayAdorner CreateArrayAdorner(ArrayViewer adornedElement)
	{
		ArrayAdorner arrayAdorner = new ArrayAdorner();
		((FrameworkElement)arrayAdorner).DataContext = new ArrayAdornerViewModel(DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)adornedElement) as ArrayViewerProxy);
		return arrayAdorner;
	}

	public void Initialize(IDesignerTool tool)
	{
		tool.VerifyArgumentIsNotNull("tool");
	}
}

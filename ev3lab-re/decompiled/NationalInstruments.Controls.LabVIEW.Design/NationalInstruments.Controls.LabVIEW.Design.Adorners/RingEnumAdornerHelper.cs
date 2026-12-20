using System.Windows;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class RingEnumAdornerHelper : ControlAdorner, IDesignerToolAdorner
{
	public RingEnumAdornerHelper(FrameworkElement adornedElement)
		: base((UIElement)(object)adornedElement, (FrameworkElement)(object)new RingEnumAdorner(adornedElement), Placement.RightOfTopRight)
	{
	}

	public void Initialize(IDesignerTool tool)
	{
		tool.VerifyArgumentIsNotNull("tool");
	}
}

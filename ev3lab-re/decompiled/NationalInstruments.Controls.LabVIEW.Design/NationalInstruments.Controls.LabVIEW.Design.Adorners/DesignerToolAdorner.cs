using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class DesignerToolAdorner : ControlAdorner, IDesignerToolAdorner
{
	public DesignerToolAdorner(UIElement adornedElement, Control adornerControl, Placement placement)
		: base(adornedElement, (FrameworkElement)(object)adornerControl, placement)
	{
	}

	public DesignerToolAdorner(UIElement adornedElement, Control adornerControl)
		: base(adornedElement, (FrameworkElement)(object)adornerControl)
	{
	}

	public void Initialize(IDesignerTool tool)
	{
		tool.VerifyArgumentIsNotNull("tool");
	}
}

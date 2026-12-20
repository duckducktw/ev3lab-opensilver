using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[Export(typeof(IPushAdornerFactory))]
[ExportMetadata("CanvasType", typeof(Canvas))]
[ExportMetadata("ModelType", typeof(FrontPanelModelElement))]
[ExportMetadata("AdornedType", typeof(EnumControl))]
public class EnumAdornerHelperFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		return new RingEnumAdornerHelper((FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null));
	}
}

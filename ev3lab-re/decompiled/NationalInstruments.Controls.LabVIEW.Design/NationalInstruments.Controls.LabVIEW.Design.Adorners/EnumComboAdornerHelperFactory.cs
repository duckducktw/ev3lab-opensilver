using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[Export(typeof(IPushAdornerFactory))]
[ExportMetadata("CanvasType", typeof(Canvas))]
[ExportMetadata("AdornedType", typeof(EnumComboControl))]
[ExportMetadata("ModelType", typeof(FrontPanelModelElement))]
public class EnumComboAdornerHelperFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		return new RingEnumAdornerHelper((FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null));
	}
}

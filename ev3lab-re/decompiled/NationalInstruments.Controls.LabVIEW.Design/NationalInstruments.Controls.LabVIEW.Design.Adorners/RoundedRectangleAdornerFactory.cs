using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[ExportMetadata("ModelType", typeof(XamlElement))]
[ExportMetadata("CanvasType", typeof(Panel))]
[Export(typeof(IPushAdornerFactory))]
[ExportMetadata("AdornedType", typeof(Rectangle))]
public class RoundedRectangleAdornerFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		return new RoundedRectangleAdorner((Rectangle)(object)((adornedElement is Rectangle) ? adornedElement : null));
	}
}

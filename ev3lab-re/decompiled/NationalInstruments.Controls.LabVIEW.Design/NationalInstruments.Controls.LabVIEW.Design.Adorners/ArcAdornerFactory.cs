using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[ExportMetadata("ModelType", typeof(XamlElement))]
[Export(typeof(IPushAdornerFactory))]
[ExportMetadata("AdornedType", typeof(LVArc))]
[ExportMetadata("CanvasType", typeof(Panel))]
public class ArcAdornerFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		return new ArcAdorner((FrameworkElement)adornedElement);
	}
}

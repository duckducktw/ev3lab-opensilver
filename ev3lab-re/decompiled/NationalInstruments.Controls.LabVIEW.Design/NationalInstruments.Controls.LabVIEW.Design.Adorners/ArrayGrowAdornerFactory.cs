using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[Export(typeof(IPushAdornerFactory))]
[ExportMetadata("CanvasType", typeof(Panel))]
[ExportMetadata("ModelType", typeof(XamlElement))]
[ExportMetadata("AdornedType", typeof(ArrayViewer))]
public class ArrayGrowAdornerFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		if (adornedElement is ArrayViewer adornedElement2)
		{
			return new ArrayGrowAdorner(adornedElement2);
		}
		return null;
	}
}

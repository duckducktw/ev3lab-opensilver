using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[ExportMetadata("CanvasType", typeof(Panel))]
[Export(typeof(IPushAdornerFactory))]
[ExportMetadata("AdornedType", typeof(ArrayViewer))]
[ExportMetadata("ModelType", typeof(ArrayViewerProxy))]
public class ArrayAdornerHelperFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		return new ArrayAdornerHelper(adornedElement as ArrayViewer);
	}
}

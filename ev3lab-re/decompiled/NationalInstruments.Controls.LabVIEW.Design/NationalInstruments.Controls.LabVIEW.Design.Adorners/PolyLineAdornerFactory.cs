using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[ExportMetadata("ModelType", typeof(XamlElement))]
[ExportMetadata("AdornedType", typeof(Path))]
[Export(typeof(IPushAdornerFactory))]
[ExportMetadata("CanvasType", typeof(Panel))]
public class PolyLineAdornerFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Path val = (Path)adornedElement;
		if (val.Data is PathGeometry)
		{
			Geometry data = val.Data;
			if (!PolyBezierAdornerFactory.IsPathPolyBezier((PathGeometry)(object)((data is PathGeometry) ? data : null)) && !PolyLineAdorner.GetNoPointEdit((DependencyObject)(object)adornedElement))
			{
				return new PolyLineAdorner((Path)(object)((adornedElement is Path) ? adornedElement : null));
			}
		}
		return null;
	}
}

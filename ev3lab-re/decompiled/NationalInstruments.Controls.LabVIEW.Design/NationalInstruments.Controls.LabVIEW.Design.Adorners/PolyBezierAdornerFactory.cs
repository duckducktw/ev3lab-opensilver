using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[ExportMetadata("AdornedType", typeof(Path))]
[ExportMetadata("ModelType", typeof(XamlElement))]
[ExportMetadata("CanvasType", typeof(Panel))]
[Export(typeof(IPushAdornerFactory))]
public class PolyBezierAdornerFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		Path val = (Path)adornedElement;
		if (val.Data is PathGeometry)
		{
			Geometry data = val.Data;
			if (IsPathPolyBezier((PathGeometry)(object)((data is PathGeometry) ? data : null)))
			{
				return new PolyBezierAdorner((Path)(object)((adornedElement is Path) ? adornedElement : null));
			}
		}
		return null;
	}

	private void AdornedElement_MouseEnter(object sender, MouseEventArgs e)
	{
	}

	public static bool IsPathPolyBezier(PathGeometry path)
	{
		PathFigureCollection figures = path.Figures;
		for (int i = 0; i < ((PresentationFrameworkCollection<PathFigure>)(object)figures).Count; i++)
		{
			PathFigure val = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[i];
			foreach (PathSegment item in (PresentationFrameworkCollection<PathSegment>)(object)val.Segments)
			{
				if (!(item is BezierSegment))
				{
					return false;
				}
			}
		}
		return true;
	}
}

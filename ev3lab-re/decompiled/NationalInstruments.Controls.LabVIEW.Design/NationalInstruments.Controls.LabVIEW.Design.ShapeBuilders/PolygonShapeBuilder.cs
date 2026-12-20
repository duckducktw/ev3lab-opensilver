using System.Windows.Shapes;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

public class PolygonShapeBuilder : PolylineShapeBuilder
{
	public PolygonShapeBuilder(XamlElement el)
		: base(el)
	{
		ShapeType = typeof(Path);
		ShapeName = "Polygon";
	}

	public override string GetHelperText()
	{
		return string.Empty;
	}
}

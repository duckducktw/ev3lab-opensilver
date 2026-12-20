using System.ComponentModel.Composition;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

[ExportMetadata("PanelType", typeof(Panel))]
[ExportMetadata("ShapeType", "Polygon")]
[Export(typeof(IShapeBuilder))]
public class PolygonShapeBuilderHelper : IShapeBuilder
{
	public ShapeBuilderBase CreateShapeBuilder(XamlElement el)
	{
		return new PolygonShapeBuilder(el);
	}
}

using System.ComponentModel.Composition;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

[ExportMetadata("ShapeType", "Polyline")]
[ExportMetadata("PanelType", typeof(Panel))]
[Export(typeof(IShapeBuilder))]
public class PolylineShapeBuilderHelper : IShapeBuilder
{
	public ShapeBuilderBase CreateShapeBuilder(XamlElement el)
	{
		return new PolylineShapeBuilder(el);
	}
}

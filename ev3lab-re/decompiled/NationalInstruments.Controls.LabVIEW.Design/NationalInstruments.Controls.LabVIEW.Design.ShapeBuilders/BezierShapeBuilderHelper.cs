using System.ComponentModel.Composition;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

[ExportMetadata("PanelType", typeof(Panel))]
[Export(typeof(IShapeBuilder))]
[ExportMetadata("ShapeType", "Bezier")]
public class BezierShapeBuilderHelper : IShapeBuilder
{
	public ShapeBuilderBase CreateShapeBuilder(XamlElement el)
	{
		return new BezierShapeBuilder(el);
	}
}

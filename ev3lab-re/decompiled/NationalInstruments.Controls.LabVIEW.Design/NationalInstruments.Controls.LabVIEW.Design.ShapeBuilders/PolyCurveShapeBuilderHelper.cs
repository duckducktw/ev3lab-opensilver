using System.ComponentModel.Composition;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

[ExportMetadata("ShapeType", "PolyCurve")]
[ExportMetadata("PanelType", typeof(Panel))]
[Export(typeof(IShapeBuilder))]
public class PolyCurveShapeBuilderHelper : IShapeBuilder
{
	public ShapeBuilderBase CreateShapeBuilder(XamlElement el)
	{
		return new PolyCurveShapeBuilder(el);
	}
}

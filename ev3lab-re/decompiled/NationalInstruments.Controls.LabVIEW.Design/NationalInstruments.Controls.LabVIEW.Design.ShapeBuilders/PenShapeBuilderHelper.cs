using System.ComponentModel.Composition;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

[ExportMetadata("PanelType", typeof(Panel))]
[Export(typeof(IShapeBuilder))]
[ExportMetadata("ShapeType", "Pen")]
public class PenShapeBuilderHelper : IShapeBuilder
{
	public ShapeBuilderBase CreateShapeBuilder(XamlElement el)
	{
		return new PenShapeBuilder(el);
	}
}

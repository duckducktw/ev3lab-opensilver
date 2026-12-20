using System.ComponentModel.Composition;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

[Export(typeof(IShapeBuilder))]
[ExportMetadata("ShapeType", "Line")]
[ExportMetadata("PanelType", typeof(Panel))]
public class LineShapeBuilderHelper : IShapeBuilder
{
	public ShapeBuilderBase CreateShapeBuilder(XamlElement el)
	{
		return new LineShapeBuilder(el);
	}
}

using System.ComponentModel.Composition;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

[ExportMetadata("PanelType", typeof(Panel))]
[Export(typeof(IShapeBuilder))]
[ExportMetadata("ShapeType", "Arc")]
public class ArcShapeBuilderHelper : IShapeBuilder
{
	public ShapeBuilderBase CreateShapeBuilder(XamlElement el)
	{
		return new ArcShapeBuilder(el);
	}
}

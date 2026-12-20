using System.Windows.Shapes;

namespace NationalInstruments.SourceModel.SilverlightSupport;

public class DependencyObjectBase : Shape
{
	protected override System.Windows.Media.Geometry DefiningGeometry => null;
}

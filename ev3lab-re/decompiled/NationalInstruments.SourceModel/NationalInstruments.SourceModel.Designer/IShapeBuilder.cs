using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Designer;

public interface IShapeBuilder
{
	ShapeBuilderBase CreateShapeBuilder(XamlElement xamlElement);
}

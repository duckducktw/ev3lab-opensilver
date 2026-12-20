using System;

namespace NationalInstruments.SourceModel.Designer;

public interface IShapeBuilderInfo
{
	string ShapeType { get; }

	Type PanelType { get; }
}

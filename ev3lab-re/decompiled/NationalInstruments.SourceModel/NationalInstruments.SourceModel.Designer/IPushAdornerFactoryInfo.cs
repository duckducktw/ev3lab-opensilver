using System;

namespace NationalInstruments.SourceModel.Designer;

public interface IPushAdornerFactoryInfo
{
	Type AdornedType { get; }

	Type ModelType { get; }

	Type CanvasType { get; }
}

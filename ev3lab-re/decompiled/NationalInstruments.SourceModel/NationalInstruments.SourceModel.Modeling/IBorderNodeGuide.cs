using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public interface IBorderNodeGuide
{
	BorderNodeGeometry ConstrainBounds(BorderNodeGeometry geometry);

	Rect EnforceDocking(BorderNodeGeometry geometry);
}

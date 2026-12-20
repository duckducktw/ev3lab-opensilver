using NationalInstruments.Controls.Rendering;

namespace NationalInstruments.Controls.Primitives;

public interface IRenderablePlot : IPlot
{
	PlotRenderer ActualRenderer { get; }

	PlotRenderer Renderer { get; set; }
}

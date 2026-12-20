using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Controls.Rendering;

namespace NationalInstruments.Controls.Primitives;

public interface IRenderableGraph : IQueryableGraph, IGraphBase
{
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "By design")]
	PlotRendererCollection DefaultPlotRenderers { get; set; }

	RenderMode ActualRenderMode { get; }
}

using System.Collections.Generic;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.Internal;

internal interface IGraphComponentManagerTarget : IRenderableGraph, IQueryableGraph, IGraphBase
{
	void InvalidatePipeline();

	void InvalidateVisuals(IEnumerable<int> plotIndices);

	void OnPlotVisualChange(int plotIndex);

	void OnScaleDataChange(IScale scale);

	void OnScaleVisualChange(IScale scale, bool add);
}

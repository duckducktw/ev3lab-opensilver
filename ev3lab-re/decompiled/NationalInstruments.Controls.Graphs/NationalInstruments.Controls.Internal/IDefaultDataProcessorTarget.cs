using System.Collections.Generic;
using System.Windows.Threading;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;

namespace NationalInstruments.Controls.Internal;

internal interface IDefaultDataProcessorTarget : IQueryableGraph, IGraphBase
{
	Dispatcher Dispatcher { get; }

	bool IsInputPlotsProcessor { get; }

	void UpdatePlotScales(int plotIndex, IList<IScale> scales);

	void ReceiveData(IDictionary<int, RelativeDataCollection> relativeData);
}

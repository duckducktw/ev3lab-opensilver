using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Data;

namespace NationalInstruments.Controls.Primitives;

public interface IWritableGraph : IQueryableGraph, IGraphBase
{
	InputDataCollection InputData { get; }

	PlotCollection InputPlots { get; }

	Plot SelectedPlot { get; set; }

	IScaleObserver GetWritableAxis(int plotIndex, Orientation orientation);

	Plot GetInputPlot(int plotIndex);

	InputData GetInputDataAt(Point screenPoint);

	void RefreshData(InputData data);
}

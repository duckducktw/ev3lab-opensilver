using System.Collections.Generic;
using System.Windows;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public abstract class ReplacePointsPolicy
{
	public int Index { get; set; }

	public List<Point> Points { get; set; }

	public abstract void Apply(DatalogDataSet dataset);
}

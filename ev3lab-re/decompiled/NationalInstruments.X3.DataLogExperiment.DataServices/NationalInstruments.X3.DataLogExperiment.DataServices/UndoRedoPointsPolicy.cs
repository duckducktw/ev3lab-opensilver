using System.Collections.Generic;
using System.Windows;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class UndoRedoPointsPolicy : ReplacePointsPolicy
{
	public UndoRedoPointsPolicy(int index, List<Point> points)
	{
		Index = index;
		Points = points;
	}

	public override void Apply(DatalogDataSet dataset)
	{
		if (Points == null)
		{
			return;
		}
		if (Points.Count == 0)
		{
			dataset.DataPoints.Clear();
			return;
		}
		if (Points.Count - Index <= dataset.DataPoints.Count)
		{
			dataset.DataPoints.RemoveRange(Index, Points.Count);
		}
		else
		{
			dataset.DataPoints.RemoveRange(Index, dataset.DataPoints.Count - Index);
		}
		dataset.DataPoints.InsertRange(Index, Points);
	}
}

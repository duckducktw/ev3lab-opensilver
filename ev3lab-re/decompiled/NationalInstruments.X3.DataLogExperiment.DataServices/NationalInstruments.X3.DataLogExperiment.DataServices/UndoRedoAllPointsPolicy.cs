using System.Collections.Generic;
using System.Windows;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class UndoRedoAllPointsPolicy : ReplacePointsPolicy
{
	public UndoRedoAllPointsPolicy(int index, List<Point> points)
	{
		Index = index;
		Points = points;
	}

	public override void Apply(DatalogDataSet dataset)
	{
		if (Points != null)
		{
			dataset.DataPoints.Clear();
			if (Points.Count > 0)
			{
				dataset.DataPoints.AddRange(Points);
			}
		}
	}
}

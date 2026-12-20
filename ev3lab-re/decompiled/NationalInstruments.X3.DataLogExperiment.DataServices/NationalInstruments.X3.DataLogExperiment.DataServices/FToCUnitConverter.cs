using System.Collections.Generic;
using System.Windows;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class FToCUnitConverter : DatasetUnitConverter
{
	public override List<Point> Convert(List<Point> points)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>(points.Count);
		foreach (Point point in points)
		{
			Point current = point;
			double num = (current.Y - 32.0) * 5.0 / 9.0;
			list.Add(new Point(current.X, num));
		}
		return list;
	}
}

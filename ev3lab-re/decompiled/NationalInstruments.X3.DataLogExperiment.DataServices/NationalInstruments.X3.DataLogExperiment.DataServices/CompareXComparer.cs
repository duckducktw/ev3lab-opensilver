using System.Collections.Generic;
using System.Windows;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class CompareXComparer : IComparer<Point>
{
	public int Compare(Point first, Point second)
	{
		return first.X.CompareTo(second.X);
	}
}

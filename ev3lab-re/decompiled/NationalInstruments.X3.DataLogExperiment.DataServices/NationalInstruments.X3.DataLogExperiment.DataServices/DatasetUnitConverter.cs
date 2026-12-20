using System.Collections.Generic;
using System.Windows;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public abstract class DatasetUnitConverter
{
	public abstract List<Point> Convert(List<Point> points);
}

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class BackCrossingsComparer : IComparer<CrossingCoordinate>
{
	public int Compare(CrossingCoordinate x, CrossingCoordinate y)
	{
		double num = x.EndCoordinate - y.EndCoordinate;
		if (!(num < 0.0))
		{
			if (num != 0.0)
			{
				return 1;
			}
			return 0;
		}
		return -1;
	}
}

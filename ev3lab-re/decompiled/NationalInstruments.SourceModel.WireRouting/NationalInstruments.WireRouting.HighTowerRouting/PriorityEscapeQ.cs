using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class PriorityEscapeQ
{
	private List<EscapePoint> EscapePoints { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal EscapePoint First()
	{
		return EscapePoints.First();
	}

	internal EscapePoint Pop()
	{
		EscapePoint result = EscapePoints[0];
		EscapePoints.RemoveAt(0);
		return result;
	}

	internal int Count()
	{
		return EscapePoints.Count;
	}

	internal void EnQueue(EscapePoint point)
	{
		int i = EscapePoints.BinarySearch(point);
		if (i < 0)
		{
			i = -i - 1;
		}
		else
		{
			for (; i < EscapePoints.Count && EscapePoints[i].Priority == point.Priority; i++)
			{
			}
		}
		EscapePoints.Insert(i, point);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal EscapePoint Peek()
	{
		if (EscapePoints.Count == 0)
		{
			return null;
		}
		return EscapePoints[0];
	}

	internal PriorityEscapeQ()
	{
		EscapePoints = new List<EscapePoint>();
	}

	internal void ReCalculatePriority(HightowerRouter autoRouter, Rect endBoundsRectangle)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		List<EscapePoint> list = new List<EscapePoint>();
		foreach (EscapePoint escapePoint in EscapePoints)
		{
			if (endBoundsRectangle.Contains(escapePoint.Location))
			{
				escapePoint.ComputePriority(autoRouter);
				list.Add(escapePoint);
			}
		}
		EscapePoints = list;
		EscapePoints.Sort();
	}
}

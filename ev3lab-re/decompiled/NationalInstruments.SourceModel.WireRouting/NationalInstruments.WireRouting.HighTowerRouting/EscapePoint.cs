using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[DebuggerDisplay("EscapePoint, Point = {Location}")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
public class EscapePoint : IComparable<EscapePoint>
{
	internal Point Location
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	internal SeedPointInfo Goals { get; private set; }

	internal LineListType LineListTypeToBeGenerated { get; private set; }

	internal int GeneratingLineIndex { get; private set; }

	internal double PathLength { get; private set; }

	internal int BendsCount { get; private set; }

	internal int CrossingCount { get; private set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal int Penalty { get; private set; }

	internal double Priority { get; private set; }

	internal double Weight { get; private set; }

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "penalty", Justification = "TODO")]
	internal EscapePoint(Point location, SeedPointInfo goals, LineListType sourceLineList, int sourceLineIndex, double pathLength, int bendsCount, int crossingCount, int penalty, double weight, HightowerRouter autoRouter)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Location = location;
		Goals = goals;
		LineListTypeToBeGenerated = sourceLineList;
		GeneratingLineIndex = sourceLineIndex;
		PathLength = pathLength;
		BendsCount = bendsCount;
		CrossingCount = crossingCount;
		Weight = weight;
		ComputePriority(autoRouter);
	}

	internal void ComputePriority(HightowerRouter autoRouter)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		double pathLength = PathLength + Scorer.DistanceScore(Location, Goals, autoRouter);
		Priority = 0.0 - Scorer.GetScore(pathLength, BendsCount + 1, CrossingCount, Penalty, Weight, autoRouter, fullRoute: false);
	}

	public int CompareTo(EscapePoint other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (Priority != other.Priority)
		{
			if (!(Priority > other.Priority))
			{
				return 1;
			}
			return -1;
		}
		return 0;
	}

	public override bool Equals(object obj)
	{
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "b", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "a", Justification = "TODO")]
	public static bool operator ==(EscapePoint a, EscapePoint b)
	{
		return object.ReferenceEquals(a, b);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "a", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "b", Justification = "TODO")]
	public static bool operator !=(EscapePoint a, EscapePoint b)
	{
		return !(a == b);
	}

	public static bool operator <(EscapePoint left, EscapePoint right)
	{
		return left.CompareTo(right) < 0;
	}

	public static bool operator >(EscapePoint left, EscapePoint right)
	{
		return left.CompareTo(right) > 0;
	}
}

using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Statistics;

[Serializable]
public class Bucket : IComparable<Bucket>
{
	private sealed class PointComparer : IComparer<Bucket>
	{
		public int Compare(Bucket bkt1, Bucket bkt2)
		{
			if (bkt2.Width == 0.0)
			{
				return -bkt1.Contains(bkt2.UpperBound);
			}
			return -bkt2.Contains(bkt1.UpperBound);
		}
	}

	private static PointComparer pointComparer = new PointComparer();

	public double LowerBound { get; set; }

	public double UpperBound { get; set; }

	public double Count { get; set; }

	public double Width => UpperBound - LowerBound;

	public static IComparer<Bucket> DefaultPointComparer => pointComparer;

	public Bucket(double lowerBound, double upperBound)
		: this(lowerBound, upperBound, 0.0)
	{
	}

	public Bucket(double lowerBound, double upperBound, double count)
	{
		if (lowerBound > upperBound)
		{
			throw new ArgumentOutOfRangeException(Resources.ArgumentLowerBoundLargerThanUpperBound);
		}
		if (count < 0.0)
		{
			throw new ArgumentOutOfRangeException(Resources.ArgumentMustBePositive);
		}
		LowerBound = lowerBound;
		UpperBound = upperBound;
		Count = count;
	}

	public object Clone()
	{
		return new Bucket(LowerBound, UpperBound, Count);
	}

	public int Contains(double x)
	{
		if (LowerBound < x)
		{
			if (UpperBound >= x)
			{
				return 0;
			}
			return 1;
		}
		return -1;
	}

	public int CompareTo(Bucket bucket)
	{
		if (UpperBound > bucket.LowerBound && LowerBound < bucket.LowerBound)
		{
			throw new ArgumentException(Resources.PartialOrderException);
		}
		if (UpperBound.AlmostEqual(bucket.UpperBound) && LowerBound.AlmostEqual(bucket.LowerBound))
		{
			return 0;
		}
		if (bucket.UpperBound <= LowerBound)
		{
			return 1;
		}
		return -1;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is Bucket))
		{
			return false;
		}
		Bucket bucket = (Bucket)obj;
		if (LowerBound.AlmostEqual(bucket.LowerBound) && UpperBound.AlmostEqual(bucket.UpperBound))
		{
			return Count.AlmostEqual(bucket.Count);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return LowerBound.GetHashCode() ^ UpperBound.GetHashCode() ^ Count.GetHashCode();
	}

	public override string ToString()
	{
		return "(" + LowerBound + ";" + UpperBound + "] = " + Count;
	}
}

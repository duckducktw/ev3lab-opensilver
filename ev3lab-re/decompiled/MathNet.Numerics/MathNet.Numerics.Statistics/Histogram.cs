using System;
using System.Collections.Generic;
using System.Text;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Statistics;

[Serializable]
public class Histogram
{
	private List<Bucket> buckets;

	private bool areBucketsSorted;

	public double LowerBound
	{
		get
		{
			LazySort();
			return buckets[0].LowerBound;
		}
	}

	public double UpperBound
	{
		get
		{
			LazySort();
			return buckets[buckets.Count - 1].UpperBound;
		}
	}

	public Bucket this[int n]
	{
		get
		{
			LazySort();
			return (Bucket)buckets[n].Clone();
		}
	}

	public int BucketCount => buckets.Count;

	public double DataCount
	{
		get
		{
			double num = 0.0;
			for (int i = 0; i < BucketCount; i++)
			{
				num += this[i].Count;
			}
			return num;
		}
	}

	public Histogram()
	{
		buckets = new List<Bucket>();
		areBucketsSorted = true;
	}

	public Histogram(IEnumerable<double> data, int nbuckets)
		: this()
	{
		if (nbuckets < 1)
		{
			throw new ArgumentOutOfRangeException("The number of bins in a histogram should be at least 1.");
		}
		double num = data.Minimum();
		double num2 = data.Maximum();
		double num3 = (num2 - num) / (double)nbuckets;
		AddBucket(new Bucket(num.Decrement(), num + num3));
		for (int i = 1; i < nbuckets; i++)
		{
			AddBucket(new Bucket(num + (double)i * num3, num + (double)(i + 1) * num3));
		}
		AddData(data);
	}

	public Histogram(IEnumerable<double> data, int nbuckets, double lower, double upper)
		: this()
	{
		if (lower > upper)
		{
			throw new ArgumentOutOfRangeException("The histogram lowerbound must be smaller than the upper bound.");
		}
		if (nbuckets < 1)
		{
			throw new ArgumentOutOfRangeException("The number of bins in a histogram should be at least 1.");
		}
		double num = (upper - lower) / (double)nbuckets;
		for (int i = 0; i < nbuckets; i++)
		{
			AddBucket(new Bucket(lower + (double)i * num, lower + (double)(i + 1) * num));
		}
		AddData(data);
	}

	public void AddData(double d)
	{
		LazySort();
		if (d < LowerBound)
		{
			buckets[0].LowerBound = d.Decrement();
			buckets[0].Count++;
		}
		else if (d > UpperBound)
		{
			buckets[BucketCount - 1].UpperBound = d;
			buckets[BucketCount - 1].Count++;
		}
		else
		{
			buckets[GetBucketIndexOf(d)].Count++;
		}
	}

	public void AddData(IEnumerable<double> data)
	{
		foreach (double datum in data)
		{
			double d = datum;
			AddData(d);
		}
	}

	public void AddBucket(Bucket bucket)
	{
		buckets.Add(bucket);
		areBucketsSorted = false;
	}

	private void LazySort()
	{
		if (!areBucketsSorted)
		{
			buckets.Sort();
			areBucketsSorted = true;
		}
	}

	public Bucket GetBucketOf(double v)
	{
		return (Bucket)buckets[GetBucketIndexOf(v)].Clone();
	}

	public int GetBucketIndexOf(double v)
	{
		LazySort();
		int num = buckets.BinarySearch(new Bucket(v, v), Bucket.DefaultPointComparer);
		if (num < 0)
		{
			throw new ArgumentException(Resources.ArgumentHistogramContainsNot);
		}
		return num;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Bucket bucket in buckets)
		{
			stringBuilder.Append(bucket.ToString());
		}
		return stringBuilder.ToString();
	}
}

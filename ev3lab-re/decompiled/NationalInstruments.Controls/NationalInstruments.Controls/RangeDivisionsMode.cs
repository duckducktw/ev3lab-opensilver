using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<RangeDivisionsMode>))]
public abstract class RangeDivisionsMode : EnumObject
{
	private sealed class AutoImpl : RangeDivisionsMode
	{
		public static readonly AutoImpl Instance = new AutoImpl();

		private static readonly IGenericMaker<Func<IDataMapper, IEnumerable, int, IList>> _autoGetDivisionsHelperMaker = GenericMemberUtility.CreateMethodMaker<IDataMapper, IEnumerable, int, IList>(new Expression<Func<IList>>[1]
		{
			() => AutoGetDivisionsHelper<double, double, DoubleDescriptor>(null, null, 0)
		});

		public override string Name => "Auto";

		public override bool RequiresDivisionsEstimate => true;

		private AutoImpl()
		{
		}

		public override IList<TData> GetDivisions<TData>(IRangeDataMapper<TData> mapper, int divisionsEstimate)
		{
			Func<IDataMapper, IEnumerable, int, IList> func = _autoGetDivisionsHelperMaker.Make(typeof(TData));
			return (IList<TData>)func(mapper, null, divisionsEstimate);
		}

		public override IList<TData> GetSubdivisions<TData>(IRangeDataMapper<TData> mapper, IList<TData> dependentDivisions)
		{
			Func<IDataMapper, IEnumerable, int, IList> func = _autoGetDivisionsHelperMaker.Make(typeof(TData));
			return (IList<TData>)func(mapper, dependentDivisions, 0);
		}

		private static IList AutoGetDivisionsHelper<TData, TOffset, TOperations>(IDataMapper dataMapper, IEnumerable dependentDivisions, int divisionsEstimate) where TOperations : struct, IOpAddition<TData, TOffset>, IOpSubtraction<TData, TOffset>, IOpComparison<TData>, IOpComparison<TOffset>
		{
			TOperations val = default;
			IRangeDataMapper<TData> rangeDataMapper = Proxy.UnwrapTo<IRangeDataMapper<TData>>(dataMapper);
			IList<TData> list = (IList<TData>)dependentDivisions;
			if (list == null)
			{
				RangeAutoDivider<TData> rangeAutoDivider = new RangeAutoDivider<TData>();
				rangeAutoDivider.Range = rangeDataMapper.Range;
				RangeAutoDivider<TData> rangeAutoDivider2 = rangeAutoDivider;
				return rangeAutoDivider2.SubdivideRange(divisionsEstimate, DivisionType.MajorDivisions);
			}
			if (list.Count < 2)
			{
				return Default<TData>.EmptyArray;
			}
			RangeAutoDivider<TData> rangeAutoDivider3 = new RangeAutoDivider<TData>();
			rangeAutoDivider3.Range = rangeDataMapper.Range;
			RangeAutoDivider<TData> rangeAutoDivider4 = rangeAutoDivider3;
			IList<TData> list2 = list;
			if (list2 != null && list2.Count < 2)
			{
				list2 = rangeAutoDivider4.SubdivideRange(divisionsEstimate, DivisionType.MinorDivisions);
			}
			divisionsEstimate = Math.Max(0, list2.Count - 1);
			bool flag = true;
			Range<TData> range = new Range<TData>(list2[0], list2[1]);
			if (list2.Count <= 2)
			{
				RangeAutoDivider<TData> rangeAutoDivider5 = new RangeAutoDivider<TData>();
				rangeAutoDivider5.Range = range;
				rangeAutoDivider4 = rangeAutoDivider5;
				IList<TData> list3 = rangeAutoDivider4.SubdivideRange(4, DivisionType.MinorDivisions);
				List<TData> list4 = new List<TData>();
				list4.AddRange(list3);
				list4.RemoveAt(list3.Count - 1);
				list4.RemoveAt(0);
				return list4;
			}
			Range<TData> range2 = new Range<TData>(list2[1], list2[2]);
			TOffset left = val.Difference(range.Maximum, range.Minimum);
			TOffset right = val.Difference(range2.Maximum, range2.Minimum);
			if (val.Compare(left, right) < 0)
			{
				flag = false;
			}
			if (!flag)
			{
				range = range2;
			}
			RangeAutoDivider<TData> rangeAutoDivider6 = new RangeAutoDivider<TData>();
			rangeAutoDivider6.Range = range;
			rangeAutoDivider4 = rangeAutoDivider6;
			TData[] source = rangeAutoDivider4.SubdivideRange(4, DivisionType.MinorDivisions);
			source = source.Distinct().ToArray();
			TOffset offset = val.Difference(source[1], source[0]);
			List<TData> list5 = new List<TData>();
			for (int i = 0; i < list2.Count - 1; i++)
			{
				range = new Range<TData>(list2[i], list2[i + 1]);
				if (flag || i > 0)
				{
					TData val2 = val.Add(range.Minimum, offset);
					TData right2 = val2;
					while (val.Compare(val2, range.Maximum) < 0 && val.Compare(val2, right2) >= 0)
					{
						list5.Add(val2);
						val2 = val.Add(val2, offset);
					}
				}
				else
				{
					TData val3 = val.Subtract(range.Maximum, offset);
					TData right3 = val3;
					while (val.Compare(val3, range.Minimum) > 0 && val.Compare(val3, right3) <= 0)
					{
						list5.Insert(0, val3);
						val3 = val.Subtract(val3, offset);
					}
				}
			}
			return list5;
		}
	}

	private sealed class CountImpl : RangeDivisionsMode
	{
		private static readonly IGenericMaker<Func<IDataMapper, IEnumerable, int, IList>> _countGetDivisionsHelperMaker = GenericMemberUtility.CreateMethodMaker<IDataMapper, IEnumerable, int, IList>(new Expression<Func<IList>>[1]
		{
			() => CountGetDivisionsHelper<double, double, DoubleDescriptor>(null, null, 0)
		});

		private int _count;

		public override string Name => "Count";

		public CountImpl(int count)
		{
			_count = count;
		}

		public override string ToString()
		{
			return Name + ": " + _count;
		}

		protected override int CompareParameters(EnumObject other)
		{
			CountImpl countImpl = other.AssertType<CountImpl>(new string[0]);
			return _count.CompareTo(countImpl._count);
		}

		public override IList<TData> GetDivisions<TData>(IRangeDataMapper<TData> mapper, int divisionsEstimate)
		{
			Func<IDataMapper, IEnumerable, int, IList> func = _countGetDivisionsHelperMaker.Make(typeof(TData));
			return (IList<TData>)func(mapper, null, _count);
		}

		public override IList<TData> GetSubdivisions<TData>(IRangeDataMapper<TData> mapper, IList<TData> dependentDivisions)
		{
			Func<IDataMapper, IEnumerable, int, IList> func = _countGetDivisionsHelperMaker.Make(typeof(TData));
			return (IList<TData>)func(mapper, dependentDivisions, _count);
		}

		private static IList CountGetDivisionsHelper<TData, TOffset, TOperations>(IDataMapper dataMapper, IEnumerable dependentDivisions, int desiredCount) where TOperations : struct, IOpAddition<TData, TOffset>, IOpSubtraction<TData, TOffset>, IOpScalarMultiplication<TData>, IOpScalarMultiplication<TOffset>, IOpComparison<TData>
		{
			TOperations val = default;
			IRangeDataMapper<TData> rangeDataMapper = Proxy.UnwrapTo<IRangeDataMapper<TData>>(dataMapper);
			IList<TData> list = (IList<TData>)dependentDivisions;
			if (list == null)
			{
				List<TData> list2 = new List<TData>();
				if (desiredCount > 2)
				{
					TOffset value = val.Multiply(val.Difference(rangeDataMapper.Range.Maximum, rangeDataMapper.Range.Minimum), 1.0 / (double)(desiredCount - 1));
					TData minimum = rangeDataMapper.Range.Minimum;
					for (int i = 1; i < desiredCount - 1; i++)
					{
						list2.Add(val.Add(minimum, val.Multiply(value, i)));
					}
				}
				list2.Insert(0, rangeDataMapper.Range.Minimum);
				list2.Add(rangeDataMapper.Range.Maximum);
				return list2;
			}
			int count = list.Count;
			count = list.Count - 1;
			count.GuardValue("majorCount").Satisfies(count >= 1, "There must be at least two major divisions to create any minor divisions", new object[0]);
			TOffset offset = val.Multiply(val.Difference(list[1], list[0]), 1.0 / (double)(desiredCount + 1));
			IList<TData> list3 = new List<TData>();
			for (int j = 0; j < count; j++)
			{
				TData value2 = list[j];
				_ = list[j + 1];
				TData val2 = val.Add(value2, offset);
				for (int k = 0; k < desiredCount; k++)
				{
					if (rangeDataMapper.Contains(val2))
					{
						list3.Add(val2);
					}
					val2 = val.Add(val2, offset);
				}
			}
			return (IList)list3;
		}
	}

	private sealed class IntervalImpl : RangeDivisionsMode
	{
		private static readonly IGenericMaker<Func<IDataMapper, object, object, IList>> _majorDivisionsMaker = GenericMemberUtility.CreateMethodMaker<IDataMapper, object, object, IList>(new Expression<Func<IList>>[1]
		{
			() => GetMajorDivisionsForInterval<double, double, DoubleDescriptor>(null, null, null)
		});

		private static readonly IGenericMaker<Func<IDataMapper, object, object, IEnumerable, IList>> _minorDivisionsMaker = GenericMemberUtility.CreateMethodMaker<IDataMapper, object, object, IEnumerable, IList>(new Expression<Func<IList>>[1]
		{
			() => GetMinorDivisionsForInterval<double, double, DoubleDescriptor>(null, null, null, null)
		});

		private object _intervalBase;

		private object _interval;

		public override string Name => "Interval";

		public IntervalImpl(object intervalBase, object interval)
		{
			_intervalBase = intervalBase;
			_interval = interval;
		}

		public override string ToString()
		{
			return string.Concat(new object[5] { Name, ": ", _intervalBase, ", ", _interval });
		}

		protected override int CompareParameters(EnumObject other)
		{
			return string.CompareOrdinal(ToString(), other.ToString());
		}

		public override IList<TData> GetDivisions<TData>(IRangeDataMapper<TData> mapper, int divisionsEstimate)
		{
			Func<IDataMapper, object, object, IList> func = _majorDivisionsMaker.Make(typeof(TData));
			return (IList<TData>)func(mapper, _intervalBase, _interval);
		}

		public override IList<TData> GetSubdivisions<TData>(IRangeDataMapper<TData> mapper, IList<TData> dependentDivisions)
		{
			Func<IDataMapper, object, object, IEnumerable, IList> func = _minorDivisionsMaker.Make(typeof(TData));
			return (IList<TData>)func(mapper, _intervalBase, _interval, dependentDivisions);
		}

		private static IList GetMajorDivisionsForInterval<TData, TOffset, TOperations>(IRangeDataMapper<TData> mapper, object intervalBase, object interval) where TOperations : struct, IOpComparison<TData>, IOpNumeric<TData>, IOpAddition<TData, TOffset>, IOpDivision<TData, TOffset>, IOpSubtraction<TData, TOffset>
		{
			TOperations val = default;
			Range<TData> range = mapper.Range;
			TData val2 = ConversionUtility.ConvertToType<TData>(intervalBase);
			TOffset offset = ConversionUtility.ConvertToType<TOffset>(interval);
			while (val.Compare(val.Add(val2, offset), range.Minimum) <= 0)
			{
				val2 = val.Add(val2, offset);
			}
			while (val.Compare(val2, range.Minimum) > 0)
			{
				val2 = val.Subtract(val2, offset);
			}
			TData val3 = val2;
			List<TData> list = new List<TData>();
			while (val.Compare(val3, range.Maximum) < 0)
			{
				list.Add(val3);
				val3 = val.Add(val3, offset);
			}
			list.Add(val3);
			return list;
		}

		private static IList GetMinorDivisionsForInterval<TData, TOffset, TOperations>(IRangeDataMapper<TData> mapper, object intervalBase, object interval, IEnumerable majorDivisions) where TOperations : struct, IOpComparison<TData>, IOpNumeric<TData>, IOpAddition<TData, TOffset>, IOpDivision<TData, TOffset>, IOpSubtraction<TData, TOffset>
		{
			TOperations val = default;
			Range<TData> range = mapper.Range;
			IList<TData> list = (IList<TData>)majorDivisions;
			TData val2 = ConversionUtility.ConvertToType<TData>(intervalBase);
			TOffset offset = ConversionUtility.ConvertToType<TOffset>(interval);
			while (val.Compare(val2, range.Minimum) < 0)
			{
				val2 = val.Add(val2, offset);
			}
			while (val.Compare(val.Subtract(val2, offset), range.Minimum) > 0)
			{
				val2 = val.Subtract(val2, offset);
			}
			TData val3 = ((val.Compare(val2, list[0]) != 0) ? val2 : val.Add(val2, offset));
			int num = 1;
			List<TData> list2 = new List<TData>();
			IOpContinuous<TData> opContinuous = val as IOpContinuous<TData>;
			while (val.Compare(val3, range.Maximum) < 0)
			{
				int digits = opContinuous.MaximumRoundDigits / 2;
				TData val4 = opContinuous.Round(val3, digits);
				TData right = opContinuous.Round(list[num], digits);
				if (val.Compare(val4, right) < 0)
				{
					list2.Add(val4);
				}
				if (val.Compare(val.Add(val4, offset), right) > 0)
				{
					num++;
				}
				val3 = val.Add(val4, offset);
			}
			return list2;
		}
	}

	public static RangeDivisionsMode Auto => AutoImpl.Instance;

	public sealed override Type UnderlyingType => typeof(RangeDivisionsMode);

	public virtual bool RequiresDivisionsEstimate => false;

	public static RangeDivisionsMode CreateCountMode(int count)
	{
		count.GuardParam("count").GreaterThanZero();
		return new CountImpl(count);
	}

	public static RangeDivisionsMode CreateIntervalMode(object intervalBase, object interval)
	{
		return new IntervalImpl(intervalBase, interval);
	}

	public abstract IList<TData> GetDivisions<TData>(IRangeDataMapper<TData> mapper, int divisionsEstimate);

	public abstract IList<TData> GetSubdivisions<TData>(IRangeDataMapper<TData> mapper, IList<TData> dependentDivisions);
}

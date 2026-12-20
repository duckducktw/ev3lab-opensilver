using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

[TypeConverter(typeof(EnumObjectConverter<RangeAdjuster>))]
public abstract class RangeAdjuster : EnumObject
{
	private sealed class NoneAdjuster : RangeAdjuster
	{
		public override string Name => "None";

		protected override Range<TData> GetAdjustedRangeCore<TData>(IEnumerable<Buffer<TData>> data, IRangeDataMapper<TData> mapper)
		{
			return mapper.Range;
		}
	}

	private sealed class FitExactlyAdjuster : RangeAdjuster
	{
		public override string Name => "FitExactly";

		protected override Range<TData> GetAdjustedRangeCore<TData>(IEnumerable<Buffer<TData>> data, IRangeDataMapper<TData> mapper)
		{
			data.GuardParam("data").NotNull();
			Func<IEnumerable<IBuffer>, IDataMapper, IRange> func = _getAdjustedRangeHelperMaker.Make(typeof(TData));
			return (Range<TData>)(object)func(data.Cast<IBuffer>(), mapper);
		}
	}

	private sealed class FitVisibleExactlyAdjuster : RangeAdjuster
	{
		public override bool RequiresVisibleData => true;

		public override string Name => "FitVisibleExactly";

		protected override Range<TData> GetAdjustedRangeCore<TData>(IEnumerable<Buffer<TData>> data, IRangeDataMapper<TData> mapper)
		{
			return _fitExactlyInstance.GetAdjustedRangeCore(data, mapper);
		}
	}

	private sealed class FitLooselyAdjuster : RangeAdjuster
	{
		public override string Name => "FitLoosely";

		protected override Range<TData> GetAdjustedRangeCore<TData>(IEnumerable<Buffer<TData>> data, IRangeDataMapper<TData> mapper)
		{
			Range<TData> result = _fitExactlyInstance.GetAdjustedRangeCore(data, mapper);
			TData minimum = result.Minimum;
			TData maximum = result.Maximum;
			IOpPower<TData, TData> opPower = mapper.Descriptor as IOpPower<TData, TData>;
			IOpDivision<TData, TData> opDivision = mapper.Descriptor as IOpDivision<TData, TData>;
			IOpContinuous<TData> opContinuous = mapper.Descriptor as IOpContinuous<TData>;
			IOpLosslessConversion<double, TData> opLosslessConversion = mapper.Descriptor as IOpLosslessConversion<double, TData>;
			IOpSubtraction<TData, TData> opSubtraction = mapper.Descriptor as IOpSubtraction<TData, TData>;
			IOpMultiplication<TData, TData> opMultiplication = mapper.Descriptor as IOpMultiplication<TData, TData>;
			if (new object[6] { opPower, opDivision, opContinuous, opLosslessConversion, opSubtraction, opMultiplication }.All((object o) => o != null))
			{
				TData value = opSubtraction.Difference(maximum, minimum);
				TData logBase = opLosslessConversion.Convert(10.0);
				TData value2 = opPower.Logarithm(logBase, value);
				TData value3 = opContinuous.Round(value2);
				TData offset = opLosslessConversion.Convert(1.0);
				TData power = opSubtraction.Subtract(value3, offset);
				TData factor = opPower.Power(logBase, power);
				TData val = opMultiplication.Multiply(opContinuous.Floor(opDivision.Divide(minimum, factor)), factor);
				TData val2 = opMultiplication.Multiply(opContinuous.Ceiling(opDivision.Divide(maximum, factor)), factor);
				if (!IsSpecialValue<TData>(val, val2))
				{
					result = new Range<TData>(val, val2);
				}
			}
			return result;
		}
	}

	private sealed class FitVisibleLooselyAdjuster : RangeAdjuster
	{
		public override bool RequiresVisibleData => true;

		public override string Name => "FitVisibleLoosely";

		protected override Range<TData> GetAdjustedRangeCore<TData>(IEnumerable<Buffer<TData>> data, IRangeDataMapper<TData> mapper)
		{
			return _fitLooselyInstance.GetAdjustedRangeCore(data, mapper);
		}
	}

	private sealed class ContinuousChartingAdjuster : RangeAdjuster
	{
		public override string Name => "ContinuousChart";

		protected override Range<TData> GetAdjustedRangeCore<TData>(IEnumerable<Buffer<TData>> data, IRangeDataMapper<TData> mapper)
		{
			data.GuardParam("data").NotNull();
			Func<IEnumerable<IBuffer>, IDataMapper, IRange> func = _getChartAdjustedRangeHelperMaker.Make(typeof(TData));
			return (Range<TData>)(object)func(data.Cast<IBuffer>(), mapper);
		}
	}

	private sealed class PagedChartingAdjuster : RangeAdjuster
	{
		public override string Name => "PagedChart";

		protected override Range<TData> GetAdjustedRangeCore<TData>(IEnumerable<Buffer<TData>> data, IRangeDataMapper<TData> mapper)
		{
			data.GuardParam("data").NotNull();
			Func<IEnumerable<IBuffer>, IDataMapper, IRange> func = _getPagedChartingRangeHelperMaker.Make(typeof(TData));
			return (Range<TData>)(object)func(data.Cast<IBuffer>(), mapper);
		}
	}

	private static readonly RangeAdjuster _noneInstance = new NoneAdjuster();

	private static readonly RangeAdjuster _fitExactlyInstance = new FitExactlyAdjuster();

	private static readonly RangeAdjuster _fitVisibleExactlyInstance = new FitVisibleExactlyAdjuster();

	private static readonly RangeAdjuster _fitLooselyInstance = new FitLooselyAdjuster();

	private static readonly RangeAdjuster _fitVisibleLooselyInstance = new FitVisibleLooselyAdjuster();

	private static readonly RangeAdjuster _continuousChartingInstance = new ContinuousChartingAdjuster();

	private static readonly RangeAdjuster _pagedChartingInstance = new PagedChartingAdjuster();

	private static readonly IGenericMaker<Func<IEnumerable<IBuffer>, IDataMapper, IRange>> _getAdjustedRangeHelperMaker = GenericMemberUtility.CreateMethodMaker<IEnumerable<IBuffer>, IDataMapper, IRange>(new Expression<Func<IRange>>[1]
	{
		() => GetAdjustedRangeHelper<double, double, DoubleDescriptor>(null, null)
	});

	private static readonly IGenericMaker<Func<IEnumerable<IBuffer>, IDataMapper, IRange>> _getChartAdjustedRangeHelperMaker = GenericMemberUtility.CreateMethodMaker<IEnumerable<IBuffer>, IDataMapper, IRange>(new Expression<Func<IRange>>[1]
	{
		() => GetChartAdjustedRangeHelper<double, double, DoubleDescriptor>(null, null)
	});

	private static readonly IGenericMaker<Func<IEnumerable<IBuffer>, IDataMapper, IRange>> _getPagedChartingRangeHelperMaker = GenericMemberUtility.CreateMethodMaker<IEnumerable<IBuffer>, IDataMapper, IRange>(new Expression<Func<IRange>>[1]
	{
		() => GetPagedChartingRangeHelper<double, double, DoubleDescriptor>(null, null)
	});

	public static RangeAdjuster None => _noneInstance;

	public static RangeAdjuster FitExactly => _fitExactlyInstance;

	public static RangeAdjuster FitVisibleExactly => _fitVisibleExactlyInstance;

	public static RangeAdjuster FitLoosely => _fitLooselyInstance;

	public static RangeAdjuster FitVisibleLoosely => _fitVisibleLooselyInstance;

	public static RangeAdjuster ContinuousChart => _continuousChartingInstance;

	public static RangeAdjuster PagedChart => _pagedChartingInstance;

	public virtual bool RequiresVisibleData => false;

	public sealed override Type UnderlyingType => typeof(RangeAdjuster);

	public Range<TData> GetAdjustedRange<TData>(BufferCollection<TData> data, IRangeDataMapper<TData> mapper)
	{
		data.GuardParam("data").NotNull();
		mapper.GuardParam("mapper").NotNull();
		return GetAdjustedRangeCore(data, mapper);
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "This will just have to do for now")]
	protected abstract Range<TData> GetAdjustedRangeCore<TData>(IEnumerable<Buffer<TData>> data, IRangeDataMapper<TData> mapper);

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	internal static bool GetMinMax<TData, TOffset, TOperations>(IEnumerable<Buffer<TData>> data, ref TData min, ref TData max) where TOperations : struct, IOpComparison<TData>, IOpAddition<TData, TOffset>, IOpSubtraction<TData, TOffset>, IOpScalarMultiplication<TData>, IOpNumeric<TData>
	{
		bool flag = true;
		TOperations val = default;
		foreach (Buffer<TData> datum in data)
		{
			if (datum == null || datum.Size <= 0)
			{
				continue;
			}
			NamedIndicesTrait namedIndicesTrait = datum.Traits.GetTraits<NamedIndicesTrait>().FirstOrDefault();
			MonotonicityTrait monotonicityTrait = datum.Traits.GetTraits<MonotonicityTrait>().FirstOrDefault();
			if (namedIndicesTrait != null)
			{
				List<int> list = namedIndicesTrait.Indices.ToList();
				if (list.IsEmpty())
				{
					continue;
				}
				if (list.Count == 1 && flag)
				{
					TOffset offset = val.Difference(max, min);
					TData value = val.Add(val.Zero, offset);
					TData left = val.Multiply(value, 0.5);
					TOffset offset2 = val.Difference(left, val.Zero);
					max = val.Add(datum[list[0]], offset2);
					min = val.Subtract(datum[list[0]], offset2);
					continue;
				}
				foreach (int index3 in namedIndicesTrait.Indices)
				{
					TData val2 = datum[index3];
					if (!IsSpecialValue<TData>(val2))
					{
						if (flag)
						{
							min = val2;
							max = val2;
							flag = false;
						}
						else if (val.Compare(val2, min) < 0)
						{
							min = val2;
						}
						else if (val.Compare(val2, max) > 0)
						{
							max = val2;
						}
					}
				}
				continue;
			}
			if (monotonicityTrait != null && monotonicityTrait.Monotonicity == Monotonicity.Increasing)
			{
				if (!IsSpecialValue<TData>(datum[0]))
				{
					if (flag)
					{
						min = datum[0];
						max = datum[datum.Size - 1];
						flag = false;
					}
					else
					{
						TData val3 = datum[0];
						TData val4 = datum[datum.Size - 1];
						min = ((val.Compare(val3, min) < 0) ? val3 : min);
						max = ((val.Compare(val4, max) > 0) ? val4 : max);
					}
				}
				continue;
			}
			TraitScope scope = new TraitScope(0, datum.Size);
			TraitQueryOptions traitQueryOptions = new TraitQueryOptions();
			traitQueryOptions.CreateMissingTraits = true;
			traitQueryOptions.Scope = scope;
			traitQueryOptions.ScopeComparison = ScopeComparison.Equals;
			traitQueryOptions.TraitType = typeof(ExtremeSamplesTrait);
			TraitQueryOptions query = traitQueryOptions;
			IEnumerable<ExtremeSamplesTrait> source = datum.Traits.GetTraits(query).Cast<ExtremeSamplesTrait>();
			if (source.Count() > 0)
			{
				int index = source.First().MinimumIndices.FirstOrDefault();
				TData val5 = datum[index];
				int index2 = source.First().MaximumIndices.FirstOrDefault();
				TData val6 = datum[index2];
				if (!IsSpecialValue<TData>(val5))
				{
					if (flag)
					{
						min = val5;
					}
					else if (val.Compare(val5, min) < 0)
					{
						min = val5;
					}
				}
				if (!IsSpecialValue<TData>(val6))
				{
					if (flag)
					{
						max = val6;
					}
					else if (val.Compare(val6, max) > 0)
					{
						max = val6;
					}
				}
				flag = false;
				continue;
			}
			foreach (TData item in datum.Where((TData v) => !IsSpecialValue<TData>(v)))
			{
				if (flag)
				{
					flag = false;
					min = (max = item);
					continue;
				}
				if (val.Compare(item, min) < 0)
				{
					min = item;
				}
				if (val.Compare(item, max) > 0)
				{
					max = item;
				}
			}
		}
		return !flag;
	}

	private static bool IsSpecialValue<T>(params T[] values)
	{
		if ((object)typeof(T) == typeof(double))
		{
			return values.Any((T value) => DataConverter.Convert<double>(value).IsSpecialValue());
		}
		return false;
	}

	private static IRange GetAdjustedRangeHelper<TData, TOffset, TOperations>(IEnumerable<IBuffer> data, IRangeDataMapper<TData> mapper) where TOperations : struct, IOpAddition<TData, TOffset>, IOpSubtraction<TData, TOffset>, IOpComparison<TData>, IOpScalarMultiplication<TData>, IOpNumeric<TData>
	{
		TOperations val = default;
		Range<TData> range = mapper.Range;
		TData min = range.Minimum;
		TData max = range.Maximum;
		GetMinMax<TData, TOffset, TOperations>(data.Cast<Buffer<TData>>(), ref min, ref max);
		if (val.Compare(min, max) == 0)
		{
			if (val.Compare(range.Minimum, max) < 0)
			{
				TOffset offset = val.Difference(max, range.Minimum);
				min = range.Minimum;
				max = val.Add(max, offset);
			}
			else
			{
				TOffset offset2 = val.Difference(range.Maximum, max);
				max = range.Maximum;
				min = val.Subtract(min, offset2);
			}
		}
		return new Range<TData>(min, max);
	}

	private static IRange GetChartAdjustedRangeHelper<TData, TOffset, TOperations>(IEnumerable<IBuffer> data, IRangeDataMapper<TData> mapper) where TOperations : struct, IOpAddition<TData, TOffset>, IOpSubtraction<TData, TOffset>, IOpComparison<TData>, IOpNumeric<TData>, IOpScalarMultiplication<TData>
	{
		TOperations val = default;
		Range<TData> range = mapper.Range;
		TData min = range.Minimum;
		TData max = range.Maximum;
		GetMinMax<TData, TOffset, TOperations>(data.Cast<Buffer<TData>>(), ref min, ref max);
		TOffset offset = val.Difference(range.Maximum, range.Minimum);
		TData val2 = val.Subtract(max, offset);
		int num = val.Compare(val2, max);
		if (num < 0 && (!range.Contains(max) || val.Compare(max, range.Minimum) == 0))
		{
			if (val.Compare(val2, val.Zero) < 0 || val.Compare(val2, max) > 0)
			{
				val2 = val.Zero;
				max = val.Add(val2, offset);
			}
			range = new Range<TData>(val2, max);
		}
		return range;
	}

	private static IRange GetPagedChartingRangeHelper<TData, TOffset, TOperations>(IEnumerable<IBuffer> data, IRangeDataMapper<TData> mapper) where TOperations : struct, IOpAddition<TData, TOffset>, IOpSubtraction<TData, TOffset>, IOpComparison<TData>, IOpNumeric<TData>, IOpScalarMultiplication<TData>
	{
		TOperations val = default;
		Range<TData> range = mapper.Range;
		TData min = default;
		TData max = default;
		GetMinMax<TData, TOffset, TOperations>(data.Cast<Buffer<TData>>(), ref min, ref max);
		TOffset offset = val.Difference(range.Maximum, range.Minimum);
		if (val.Compare(max, range.Maximum) >= 0)
		{
			range = new Range<TData>(val.Add(range.Minimum, offset), val.Add(range.Maximum, offset));
		}
		return range;
	}
}

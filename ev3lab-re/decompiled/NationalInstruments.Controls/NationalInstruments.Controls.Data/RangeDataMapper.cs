using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public abstract class RangeDataMapper<TData, TOperations> : IRangeDataMapper<TData>, IDataMapper<TData>, IDataMapper where TOperations : struct, IDataTypeDescriptor<TData>, IOpComparison<TData>
{
	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Descriptors are immutable.")]
	protected static readonly TOperations Ops = default;

	private readonly ScopedVariable<string> _source = new ScopedVariable<string>("Range Data Mapper Adjusting", null);

	private SingleItemCache<Pair<Range<TData>, bool>, IRangeDataMapperCalculator<TData>> _mapperCalculator;

	private bool _privateBackingFieldForProperty_IsInverted;

	private RangeAdjuster _privateBackingFieldForProperty_RangeAdjuster;

	private Range<TData> _privateBackingFieldForProperty_Range;

	private EventHandler<DataMapperChangedEventArgs> _privateBackingFieldForEvent_DataMapperChanged;

	public Type DataType => typeof(TData);

	public IDataTypeDescriptor<TData> Descriptor => Ops;

	public bool IsInverted
	{
		get
		{
			return _privateBackingFieldForProperty_IsInverted;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_privateBackingFieldForProperty_IsInverted, value))
			{
				bool privateBackingFieldForProperty_IsInverted = _privateBackingFieldForProperty_IsInverted;
				_privateBackingFieldForProperty_IsInverted = value;
				IsInvertedChanged(privateBackingFieldForProperty_IsInverted);
			}
		}
	}

	public RangeAdjuster RangeAdjuster
	{
		get
		{
			return _privateBackingFieldForProperty_RangeAdjuster;
		}
		set
		{
			value.GuardParam("value").NotNull();
			if (!EqualityComparer<RangeAdjuster>.Default.Equals(_privateBackingFieldForProperty_RangeAdjuster, value))
			{
				_privateBackingFieldForProperty_RangeAdjuster = value;
			}
		}
	}

	public Range<TData> Range
	{
		get
		{
			return _privateBackingFieldForProperty_Range;
		}
		set
		{
			value.GuardParam("value").Satisfies(CanAcceptRange(value), "Range must be valid.", new object[0]);
			if (!EqualityComparer<Range<TData>>.Default.Equals(_privateBackingFieldForProperty_Range, value))
			{
				Range<TData> privateBackingFieldForProperty_Range = _privateBackingFieldForProperty_Range;
				_privateBackingFieldForProperty_Range = value;
				RangeChanged(privateBackingFieldForProperty_Range);
			}
		}
	}

	public event EventHandler<DataMapperChangedEventArgs> DataMapperChanged
	{
		add
		{
			_privateBackingFieldForEvent_DataMapperChanged = (EventHandler<DataMapperChangedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_DataMapperChanged, value);
		}
		remove
		{
			_privateBackingFieldForEvent_DataMapperChanged = (EventHandler<DataMapperChangedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_DataMapperChanged, value);
		}
	}

	private void InitializeInstance()
	{
		_mapperCalculator = new SingleItemCache<Pair<Range<TData>, bool>, IRangeDataMapperCalculator<TData>>((Pair<Range<TData>, bool> parameters) => CreateMapperCalculator(parameters.Item1, parameters.Item2));
	}

	public void Transform(double panFactor, double zoomFactor)
	{
		panFactor.GuardParam("panFactor").NotSpecialValue();
		zoomFactor.GuardParam("zoomFactor").NotSpecialValue().GreaterThanZero();
		Range<TData> range = Range;
		bool isInverted = IsInverted;
		IRangeDataMapperCalculator<TData> mapperCalculator = GetMapperCalculator(range, isInverted);
		if (!mapperCalculator.TryInverseMap(panFactor, out var value) || Ops.IsInfinite(value))
		{
			value = GetFallbackPoint(mapperCalculator, panFactor, 0.0);
		}
		bool flag;
		TData originalValue;
		if (!isInverted)
		{
			flag = panFactor >= 0.0;
			originalValue = range.Minimum;
		}
		else
		{
			flag = panFactor <= 0.0;
			originalValue = range.Maximum;
		}
		TData val;
		TData val2;
		if (flag)
		{
			val = mapperCalculator.ShiftByDifference(range.Maximum, originalValue, value);
			val2 = mapperCalculator.ShiftByDifference(range.Minimum, range.Maximum, val);
		}
		else
		{
			val2 = mapperCalculator.ShiftByDifference(range.Minimum, originalValue, value);
			val = mapperCalculator.ShiftByDifference(range.Maximum, range.Minimum, val2);
		}
		Range<TData> range2 = new Range<TData>(val2, val, Ops);
		IRangeDataMapperCalculator<TData> mapperCalculator2 = GetMapperCalculator(range2, isInverted);
		if (!mapperCalculator2.TryInverseMap(zoomFactor, out var value2) || Ops.IsInfinite(value2))
		{
			value2 = GetFallbackPoint(mapperCalculator2, zoomFactor, 1.0);
		}
		TData minimum;
		TData maximum;
		if (!isInverted)
		{
			minimum = val2;
			maximum = value2;
		}
		else
		{
			minimum = value2;
			maximum = val;
		}
		Range<TData> range3 = new Range<TData>(minimum, maximum, Ops);
		if (!range3.IsEmpty)
		{
			using (_source.SetValue("Transform"))
			{
				Range = range3;
			}
		}
	}

	public bool Contains(TData value)
	{
		return Range.Contains(value);
	}

	public bool CanAcceptRange(Range<TData> range)
	{
		return CanAcceptRangeCore(range);
	}

	protected virtual bool CanAcceptRangeCore(Range<TData> range)
	{
		if (!range.IsEmpty)
		{
			return !range.IsInfinite;
		}
		return false;
	}

	public Range<TData> CoerceRange(Range<TData> range)
	{
		return CanAcceptRange(range) ? range : GetValidRange(range);
	}

	protected virtual Range<TData> GetValidRange(Range<TData> range)
	{
		if (range.IsInfinite)
		{
			if ((object)Ops is IOpBounded<TData> opBounded)
			{
				TData minimum = (Ops.IsInfinite(range.Minimum) ? opBounded.MinValue : range.Minimum);
				TData maximum = (Ops.IsInfinite(range.Maximum) ? opBounded.MaxValue : range.Maximum);
				return new Range<TData>(minimum, maximum, Ops);
			}
			return Default<TData>.Range;
		}
		Range<TData> range2 = Default<TData>.Range;
		return (Ops.Compare(range.Minimum, range2.Minimum) <= 0) ? new Range<TData>(range.Minimum, range2.Maximum) : new Range<TData>(range2.Minimum, range.Maximum);
	}

	public void AdjustRange(BufferCollection<TData> data)
	{
		Range<TData> adjustedRange = RangeAdjuster.GetAdjustedRange(data, this);
		Range<TData> range = CoerceRange(adjustedRange);
		using (_source.SetValue("AdjustRange"))
		{
			Range = range;
		}
	}

	public double Map(TData value)
	{
		IRangeDataMapperCalculator<TData> mapperCalculator = GetMapperCalculator(Range, IsInverted);
		return mapperCalculator.Map(value);
	}

	public Buffer<double> Map(Buffer<TData> values)
	{
		values.GuardParam("values").NotNull();
		Range<TData> range = Range;
		bool isInverted = IsInverted;
		IRangeDataMapperCalculator<TData> calculator = GetMapperCalculator(range, isInverted);
		TryTransform<TData, double> transformer = delegate(TData value, out double relativeValue)
		{
			relativeValue = calculator.Map(value);
			return !double.IsNaN(relativeValue);
		};
		Buffer<double> buffer = values.Transform(transformer, double.NaN, RelativeValueUnit.Instance, TraitFilter);
		RelativeIntervalTrait relativeIntervalTrait = GetRelativeIntervalTrait(values.Traits);
		if (relativeIntervalTrait != null)
		{
			buffer.Traits.Add(relativeIntervalTrait);
		}
		return buffer;
	}

	public bool TryInverseMap(double relativeValue, out TData value)
	{
		IRangeDataMapperCalculator<TData> mapperCalculator = GetMapperCalculator(Range, IsInverted);
		return mapperCalculator.TryInverseMap(relativeValue, out value);
	}

	public Buffer<TData> InverseMap(Buffer<double> relativeValues, Unit unit)
	{
		relativeValues.GuardParam("relativeValues").NotNull();
		IRangeDataMapperCalculator<TData> mapperCalculator = GetMapperCalculator(Range, IsInverted);
		TryTransform<double, TData> transformer = mapperCalculator.TryInverseMap;
		return relativeValues.Transform(transformer, default, unit, TraitFilter);
	}

	public IRangeDataMapperCalculator<TData> GetMapperCalculator()
	{
		return GetMapperCalculator(Range, IsInverted);
	}

	public IRangeDataMapperCalculator<TData> GetMapperCalculator(Range<TData> range, bool isInverted)
	{
		range.GuardParam("range").Satisfies(CanAcceptRange(range), "Range is not valid.", new object[0]);
		Pair<Range<TData>, bool> source = Pair.Create(range, isInverted);
		IRangeDataMapperCalculator<TData> item = _mapperCalculator.GetItem(source);
		item.GuardValue("CreateMapperCalculator").Satisfies(item != null, "Calculator returned by CreateMapperCalculator cannot be null.", new object[0]);
		return item;
	}

	protected abstract IRangeDataMapperCalculator<TData> CreateMapperCalculator(Range<TData> range, bool isInverted);

	protected abstract bool TryMapInterval(object interval, out double relativeInterval);

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void IsInvertedChanged(bool oldValue)
	{
		DataMapperChangedEventArgs e = new DataMapperChangedEventArgs("IsInverted");
		OnDataMapperChanged(e);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void RangeChanged(Range<TData> oldValue)
	{
		DataMapperChangedEventArgs e = new DataMapperChangedEventArgs(_source.Value ?? "Range");
		OnDataMapperChanged(e);
	}

	private static TData GetFallbackPoint(IRangeDataMapperCalculator<TData> calculator, double factor, double identity)
	{
		double num = 2.0;
		double num2 = factor - identity;
		double num3 = num2 / num;
		TData value;
		while (!calculator.TryInverseMap(identity + num3, out value) || Ops.IsInfinite(value))
		{
			num *= num;
			num3 /= num;
		}
		return value;
	}

	internal bool TryMapInterval<THelper>(object interval, IOpAddition<TData, THelper> opAddition, out double relativeInterval)
	{
		if (opAddition == null)
		{
			relativeInterval = double.NaN;
			return false;
		}
		ConversionResult conversionResult = ConversionUtility.TryConvertToType(interval, typeof(THelper), out var result);
		bool flag = conversionResult != ConversionResult.LossOfIdentity;
		if (flag)
		{
			Range<TData> range = Range;
			TData value = opAddition.Add(range.Minimum, (THelper)result);
			IRangeDataMapperCalculator<TData> mapperCalculator = GetMapperCalculator(range, isInverted: false);
			relativeInterval = mapperCalculator.Map(value);
		}
		else
		{
			relativeInterval = double.NaN;
		}
		return flag;
	}

	private bool TryGetRelativeInterval(object interval, out double relativeInterval)
	{
		if (TryMapInterval(interval, out relativeInterval))
		{
			return !relativeInterval.IsSpecialValue();
		}
		return false;
	}

	private RelativeIntervalTrait GetRelativeIntervalTrait(TraitSet traits)
	{
		double target = double.PositiveInfinity;
		foreach (NamedValueTrait namedTrait in NamedValueTrait.GetNamedTraits(traits, "Interval"))
		{
			if (TryGetRelativeInterval(namedTrait.Value, out var relativeInterval))
			{
				relativeInterval.UseIfSmaller(ref target);
			}
		}
		if (!target.IsSpecialValue())
		{
			return new RelativeIntervalTrait(TraitScope.BufferScope, target);
		}
		return null;
	}

	private Trait TraitFilter(Trait trait)
	{
		int? startIndex = trait.Scope.StartIndex;
		if (startIndex.HasValue && startIndex != 0)
		{
			return null;
		}
		if (trait is RelativeIntervalTrait)
		{
			return null;
		}
		NamedValueTrait namedValueTrait = trait as NamedValueTrait;
		if (namedValueTrait != null && namedValueTrait.Name.OrdinalEqual("Interval"))
		{
			return null;
		}
		if (IsInverted)
		{
			ExtremeSamplesTrait extremeSamplesTrait = trait as ExtremeSamplesTrait;
			if (extremeSamplesTrait != null)
			{
				return new ExtremeSamplesTrait(extremeSamplesTrait.Scope, extremeSamplesTrait.MaximumIndices, extremeSamplesTrait.MinimumIndices);
			}
			MonotonicityTrait monotonicityTrait = trait as MonotonicityTrait;
			if (monotonicityTrait != null)
			{
				switch (monotonicityTrait.Monotonicity)
				{
				case Monotonicity.Decreasing:
					monotonicityTrait = MonotonicityTrait.GetTrait(monotonicityTrait.Scope, Monotonicity.Increasing);
					break;
				case Monotonicity.Increasing:
					monotonicityTrait = MonotonicityTrait.GetTrait(monotonicityTrait.Scope, Monotonicity.Decreasing);
					break;
				}
				return monotonicityTrait;
			}
		}
		return trait;
	}

	protected RangeDataMapper()
	{
		_privateBackingFieldForProperty_RangeAdjuster = RangeAdjuster.FitLoosely;
		_privateBackingFieldForProperty_Range = GetValidRange(default);
		InitializeInstance();
	}

	protected virtual void OnDataMapperChanged(DataMapperChangedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<DataMapperChangedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_DataMapperChanged, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the DataMapperChanged event.")]
	protected void OnDataMapperChanged(string source)
	{
		DataMapperChangedEventArgs e = new DataMapperChangedEventArgs(source);
		OnDataMapperChanged(e);
	}
}

using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

[SuppressMessage("Microsoft.Design", "CA1005:AvoidExcessiveParametersOnGenericTypes", Justification = "Required for strongly-typed math operations")]
public class LinearRangeDataMapper<TData, THelper, TOperations> : RangeDataMapper<TData, TOperations> where TOperations : struct, IDataTypeDescriptor<TData>, IOpComparison<TData>, IOpNumeric<TData>, IOpDigitPosition<TData>, IOpDigitPosition<THelper>, IOpAddition<TData, THelper>, IOpSubtraction<TData, THelper>, IOpScalarMultiplication<TData>, IOpScalarMultiplication<THelper>, IOpRatio<THelper>
{
	private sealed class LinearCalculator : IRangeDataMapperCalculator<TData>
	{
		private readonly Range<TData> _range;

		private readonly THelper _interval;

		private readonly bool _isInverted;

		private readonly bool _isNegativeInterval;

		public Range<TData> Range => _range;

		public bool IsInverted => _isInverted;

		public LinearCalculator(Range<TData> range, THelper interval, bool isInverted)
		{
			_range = range;
			_interval = interval;
			_isInverted = isInverted;
			_isNegativeInterval = LinearRangeDataMapper<TData, THelper, TOperations>._opSigned != null && LinearRangeDataMapper<TData, THelper, TOperations>._opSigned.Sign(_interval) < 0;
		}

		public override string ToString()
		{
			return "{0}<{1}>: Range=[{2}], IsInverted={3}".FormatWithCurrentCulture(GetType().Name, typeof(TData).Name, Range, IsInverted);
		}

		public double Map(TData value)
		{
			int num = RangeDataMapper<TData, TOperations>.Ops.Compare(value, RangeDataMapper<TData, TOperations>.Ops.Zero);
			int num2 = RangeDataMapper<TData, TOperations>.Ops.Compare(_range.Minimum, RangeDataMapper<TData, TOperations>.Ops.Zero);
			double relativeValue;
			if (num == 0 || num2 == 0 || num == num2)
			{
				bool flag = SafeDifference(value, _range.Minimum, out var difference);
				double num3 = RangeDataMapper<TData, TOperations>.Ops.Ratio(difference, _interval);
				relativeValue = ((!flag) ? num3 : (0.0 - num3));
			}
			else
			{
				THelper left = RangeDataMapper<TData, TOperations>.Ops.Difference(_range.Minimum, RangeDataMapper<TData, TOperations>.Ops.Zero);
				THelper left2 = RangeDataMapper<TData, TOperations>.Ops.Difference(value, RangeDataMapper<TData, TOperations>.Ops.Zero);
				double num4 = RangeDataMapper<TData, TOperations>.Ops.Ratio(left, _interval);
				double num5 = RangeDataMapper<TData, TOperations>.Ops.Ratio(left2, _interval);
				relativeValue = num5 - num4;
			}
			return ApplyInversion(relativeValue);
		}

		public bool TryInverseMap(double relativeValue, out TData value)
		{
			value = default;
			if (double.IsNaN(relativeValue))
			{
				return false;
			}
			relativeValue = ApplyInversion(relativeValue);
			double factor = Math.Abs(relativeValue);
			THelper offset = RangeDataMapper<TData, TOperations>.Ops.Multiply(_interval, factor);
			int num = Math.Sign(relativeValue);
			bool flag = num < 0;
			if (_isNegativeInterval)
			{
				flag = !flag;
			}
			value = (flag ? RangeDataMapper<TData, TOperations>.Ops.Subtract(_range.Minimum, offset) : RangeDataMapper<TData, TOperations>.Ops.Add(_range.Minimum, offset));
			if (MathUtility.VisibleRelativeRange.Contains(relativeValue) && !_range.Contains(value))
			{
				value = ((relativeValue > 0.5) ? _range.Maximum : _range.Minimum);
			}
			int num2 = RangeDataMapper<TData, TOperations>.Ops.Compare(value, _range.Minimum);
			return (num >= 0) ? (num2 >= 0) : (num2 <= 0);
		}

		public TData ShiftByDifference(TData value, TData originalValue, TData shiftedOriginalValue)
		{
			bool flag = SafeDifference(originalValue, shiftedOriginalValue, out var difference);
			TData val = (flag ? RangeDataMapper<TData, TOperations>.Ops.Add(value, difference) : RangeDataMapper<TData, TOperations>.Ops.Subtract(value, difference));
			int num = Math.Sign(RangeDataMapper<TData, TOperations>.Ops.Compare(val, value));
			if ((RangeDataMapper<TData, TOperations>.Ops.IsInfinite(val) || !(flag ? (num >= 0) : (num <= 0))) && LinearRangeDataMapper<TData, THelper, TOperations>._opBounded != null)
			{
				val = (flag ? LinearRangeDataMapper<TData, THelper, TOperations>._opBounded.MaxValue : LinearRangeDataMapper<TData, THelper, TOperations>._opBounded.MinValue);
			}
			return val;
		}

		private double ApplyInversion(double relativeValue)
		{
			if (!_isInverted)
			{
				return relativeValue;
			}
			return 1.0 - relativeValue;
		}

		private static bool SafeDifference(TData a, TData b, out THelper difference)
		{
			bool flag = false;
			int num = RangeDataMapper<TData, TOperations>.Ops.Compare(a, b);
			if (num < 0)
			{
				flag = !flag;
			}
			if (LinearRangeDataMapper<TData, THelper, TOperations>._opBounded != null && RangeDataMapper<TData, TOperations>.Ops.Compare(a, LinearRangeDataMapper<TData, THelper, TOperations>._opBounded.MinValue) == 0 && RangeDataMapper<TData, TOperations>.Ops.Compare(b, RangeDataMapper<TData, TOperations>.Ops.Zero) == 0)
			{
				flag = !flag;
			}
			difference = ((!flag) ? RangeDataMapper<TData, TOperations>.Ops.Difference(a, b) : RangeDataMapper<TData, TOperations>.Ops.Difference(b, a));
			return flag;
		}
	}

	private sealed class LinearOverflowCalculator : IRangeDataMapperCalculator<TData>
	{
		[DebuggerDisplay("[{Offset} + {Proportion}] {Calculator}")]
		private struct SubrangeCalculator(LinearCalculator calculator, double offset, double proportion)
		{
			public readonly LinearCalculator Calculator = calculator;

			public readonly double Offset = offset;

			public readonly double Proportion = proportion;

			public static SubrangeCalculator Create(TData minimum, TData maximum, THelper interval, double offset, double proportion)
			{
				Range<TData> range = new Range<TData>(minimum, maximum, RangeDataMapper<TData, TOperations>.Ops);
				LinearCalculator calculator = new LinearCalculator(range, interval, isInverted: false);
				return new SubrangeCalculator(calculator, offset, proportion);
			}
		}

		private readonly Range<TData> _totalRange;

		private readonly bool _isInverted;

		private readonly TData _transitionPoint;

		private readonly SubrangeCalculator _lowerRangeCalculator;

		private readonly SubrangeCalculator _upperRangeCalculator;

		public Range<TData> Range => _totalRange;

		public bool IsInverted => _isInverted;

		public LinearOverflowCalculator(Range<TData> totalRange, bool isInverted, TData transitionPoint)
		{
			_totalRange = totalRange;
			_isInverted = isInverted;
			_transitionPoint = transitionPoint;
			THelper val = RangeDataMapper<TData, TOperations>.Ops.Difference(totalRange.Minimum, transitionPoint);
			THelper val2 = RangeDataMapper<TData, TOperations>.Ops.Difference(totalRange.Maximum, transitionPoint);
			double num = RangeDataMapper<TData, TOperations>.Ops.Ratio(val, val2) / -2.0;
			_lowerRangeCalculator = SubrangeCalculator.Create(totalRange.Minimum, transitionPoint, val, 0.0, 0.0 - num);
			_upperRangeCalculator = SubrangeCalculator.Create(transitionPoint, totalRange.Maximum, val2, num, 1.0 - num);
		}

		public override string ToString()
		{
			return "{0}<{1}>: Range=[{2}], IsInverted={3}".FormatWithCurrentCulture(GetType().Name, typeof(TData).Name, Range, IsInverted);
		}

		public double Map(TData value)
		{
			int num = RangeDataMapper<TData, TOperations>.Ops.Compare(value, _transitionPoint);
			SubrangeCalculator subrangeCalculator = ((num < 0) ? _lowerRangeCalculator : _upperRangeCalculator);
			LinearCalculator calculator = subrangeCalculator.Calculator;
			double offset = subrangeCalculator.Offset;
			double proportion = subrangeCalculator.Proportion;
			double num2 = calculator.Map(value);
			double relativeValue = num2 * proportion + offset;
			return ApplyInversion(relativeValue);
		}

		public bool TryInverseMap(double relativeValue, out TData value)
		{
			relativeValue = ApplyInversion(relativeValue);
			SubrangeCalculator subrangeCalculator = ((relativeValue < _upperRangeCalculator.Offset) ? _lowerRangeCalculator : _upperRangeCalculator);
			LinearCalculator calculator = subrangeCalculator.Calculator;
			double offset = subrangeCalculator.Offset;
			double proportion = subrangeCalculator.Proportion;
			double relativeValue2 = (relativeValue - offset) / Math.Abs(proportion);
			return calculator.TryInverseMap(relativeValue2, out value);
		}

		private double ApplyInversion(double relativeValue)
		{
			if (!_isInverted)
			{
				return relativeValue;
			}
			return 1.0 - relativeValue;
		}

		public TData ShiftByDifference(TData value, TData originalValue, TData shiftedOriginalValue)
		{
			return _lowerRangeCalculator.Calculator.ShiftByDifference(value, originalValue, shiftedOriginalValue);
		}
	}

	private static readonly IOpBounded<TData> _opBounded = RangeDataMapper<TData, TOperations>.Ops as IOpBounded<TData>;

	private static readonly IOpSigned<THelper> _opSigned = RangeDataMapper<TData, TOperations>.Ops as IOpSigned<THelper>;

	public override string ToString()
	{
		return "LinearRangeDataMapper<{0},{1}>: Range=[{2}], IsInverted={3}".FormatWithCurrentCulture(typeof(TData).Name, typeof(THelper).Name, Range, IsInverted);
	}

	protected override IRangeDataMapperCalculator<TData> CreateMapperCalculator(Range<TData> range, bool isInverted)
	{
		TData minimum = range.Minimum;
		TData maximum = range.Maximum;
		bool flag = false;
		if (_opSigned != null && _opBounded != null)
		{
			int largestIntegralDigitPosition = RangeDataMapper<TData, TOperations>.Ops.GetLargestIntegralDigitPosition(minimum);
			int largestIntegralDigitPosition2 = RangeDataMapper<TData, TOperations>.Ops.GetLargestIntegralDigitPosition(maximum);
			int num = Math.Abs(largestIntegralDigitPosition2 - largestIntegralDigitPosition) + 1;
			int largestIntegralDigitPosition3 = RangeDataMapper<TData, TOperations>.Ops.GetLargestIntegralDigitPosition(_opBounded.MaxValue);
			flag = num > largestIntegralDigitPosition3;
		}
		if (flag)
		{
			THelper offset = RangeDataMapper<TData, TOperations>.Ops.Difference(minimum, RangeDataMapper<TData, TOperations>.Ops.Zero);
			TData value = RangeDataMapper<TData, TOperations>.Ops.Add(maximum, offset);
			TData transitionPoint = RangeDataMapper<TData, TOperations>.Ops.Multiply(value, 0.5);
			return new LinearOverflowCalculator(range, isInverted, transitionPoint);
		}
		THelper interval = RangeDataMapper<TData, TOperations>.Ops.Difference(maximum, minimum);
		return new LinearCalculator(range, interval, isInverted);
	}

	protected override bool TryMapInterval(object interval, out double relativeInterval)
	{
		return TryMapInterval(interval, RangeDataMapper<TData, TOperations>.Ops, out relativeInterval);
	}
}

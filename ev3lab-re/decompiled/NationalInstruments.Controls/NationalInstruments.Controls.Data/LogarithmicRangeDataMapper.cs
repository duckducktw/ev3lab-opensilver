using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

[SuppressMessage("Microsoft.Design", "CA1005:AvoidExcessiveParametersOnGenericTypes", Justification = "Required for strongly-typed math operations")]
public class LogarithmicRangeDataMapper<TData, TOperations, TLog, TLogHelper, TLogOperations> : RangeDataMapper<TData, TOperations>, ILogarithmicRangeDataMapper<TData, TLog>, IRangeDataMapper<TData>, IDataMapper<TData>, IDataMapper where TOperations : struct, IDataTypeDescriptor<TData>, IOpComparison<TData>, IOpNumeric<TData>, IOpPower<TData, TLog> where TLogOperations : struct, IDataTypeDescriptor<TLog>, IOpComparison<TLog>, IOpNumeric<TLog>, IOpDigitPosition<TLog>, IOpDigitPosition<TLogHelper>, IOpAddition<TLog, TLogHelper>, IOpSubtraction<TLog, TLogHelper>, IOpScalarMultiplication<TLog>, IOpScalarMultiplication<TLogHelper>, IOpRatio<TLogHelper>
{
	private sealed class LogarithmicCalculator : IRangeDataMapperCalculator<TData>
	{
		private readonly Range<TData> _range;

		private readonly TLog _logarithmBase;

		private readonly IRangeDataMapperCalculator<TLog> _baseCalculator;

		public Range<TData> Range => _range;

		public bool IsInverted => _baseCalculator.IsInverted;

		public LogarithmicCalculator(Range<TData> range, bool isInverted, TLog logarithmBase)
		{
			_range = range;
			_logarithmBase = logarithmBase;
			TLog minimum = Log(range.Minimum);
			TLog maximum = Log(range.Maximum);
			Range<TLog> range2 = new Range<TLog>(minimum, maximum, LogarithmicRangeDataMapper<TData, TOperations, TLog, TLogHelper, TLogOperations>._logOps);
			LinearRangeDataMapper<TLog, TLogHelper, TLogOperations> linearRangeDataMapper = new LinearRangeDataMapper<TLog, TLogHelper, TLogOperations>();
			_baseCalculator = linearRangeDataMapper.GetMapperCalculator(range2, isInverted);
		}

		public override string ToString()
		{
			return "{0}<{1}>: Range=[{2}], IsInverted={3}".FormatWithCurrentCulture(GetType().Name, typeof(TData).Name, Range, IsInverted);
		}

		public double Map(TData value)
		{
			TLog value2 = Log(value);
			return _baseCalculator.Map(value2);
		}

		public bool TryInverseMap(double relativeValue, out TData value)
		{
			bool flag = _baseCalculator.TryInverseMap(relativeValue, out var value2);
			if (flag)
			{
				value = InverseLog(value2);
				if (!LogarithmicRangeDataMapper<TData, TOperations, TLog, TLogHelper, TLogOperations>.IsGreaterThanZero(value, RangeDataMapper<TData, TOperations>.Ops))
				{
					TLog right = Log(value);
					flag = LogarithmicRangeDataMapper<TData, TOperations, TLog, TLogHelper, TLogOperations>._logOps.Compare(value2, right) == 0;
				}
			}
			else
			{
				value = default;
			}
			return flag;
		}

		public TData ShiftByDifference(TData value, TData originalValue, TData shiftedOriginalValue)
		{
			TLog value2 = Log(value);
			TLog originalValue2 = Log(originalValue);
			TLog shiftedOriginalValue2 = Log(shiftedOriginalValue);
			TLog logValue = _baseCalculator.ShiftByDifference(value2, originalValue2, shiftedOriginalValue2);
			TData val = InverseLog(logValue);
			if (RangeDataMapper<TData, TOperations>.Ops.IsInfinite(val) && (object)RangeDataMapper<TData, TOperations>.Ops is IOpBounded<TData> opBounded)
			{
				val = opBounded.MaxValue;
			}
			return val;
		}

		[DebuggerHidden]
		private TLog Log(TData value)
		{
			return RangeDataMapper<TData, TOperations>.Ops.Logarithm(_logarithmBase, value);
		}

		[DebuggerHidden]
		private TData InverseLog(TLog logValue)
		{
			return RangeDataMapper<TData, TOperations>.Ops.Power(_logarithmBase, logValue);
		}
	}

	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "Descriptors are immutable.")]
	private static readonly TLogOperations _logOps = default;

	private static readonly IOpAddition<TData, TData> _opAddition = RangeDataMapper<TData, TOperations>.Ops as IOpAddition<TData, TData>;

	private static readonly TLog _defaultLogarithmBase = RangeDataMapper<TData, TOperations>.Ops.Base10;

	private TLog _privateBackingFieldForProperty_LogarithmBase;

	public TLog LogarithmBase
	{
		get
		{
			return _privateBackingFieldForProperty_LogarithmBase;
		}
		set
		{
			value.GuardParam("value").Satisfies(CanAcceptLogarithmBase(value), "Logarithm base must be valid.", new object[0]);
			if (!EqualityComparer<TLog>.Default.Equals(_privateBackingFieldForProperty_LogarithmBase, value))
			{
				TLog privateBackingFieldForProperty_LogarithmBase = _privateBackingFieldForProperty_LogarithmBase;
				_privateBackingFieldForProperty_LogarithmBase = value;
				LogarithmBaseChanged(privateBackingFieldForProperty_LogarithmBase);
			}
		}
	}

	public override string ToString()
	{
		return "LogarithmicRangeDataMapper<{0},{1}>: Range=[{2}], IsInverted={3}, LogarithmBase={4}".FormatWithCurrentCulture(typeof(TData).Name, typeof(TLog).Name, Range, IsInverted, LogarithmBase);
	}

	public bool CanAcceptLogarithmBase(TLog logarithmBase)
	{
		return IsGreaterThanZero(logarithmBase, _logOps);
	}

	protected override bool CanAcceptRangeCore(Range<TData> range)
	{
		if (base.CanAcceptRangeCore(range))
		{
			return IsGreaterThanZero(range.Minimum, RangeDataMapper<TData, TOperations>.Ops);
		}
		return false;
	}

	protected override Range<TData> GetValidRange(Range<TData> range)
	{
		Range<TData> result = (base.CanAcceptRangeCore(range) ? range : base.GetValidRange(range));
		if (!IsGreaterThanZero(result.Minimum, RangeDataMapper<TData, TOperations>.Ops))
		{
			result = ((RangeDataMapper<TData, TOperations>.Ops.Compare(result.Maximum, RangeDataMapper<TData, TOperations>.Ops.One) > 0) ? new Range<TData>(RangeDataMapper<TData, TOperations>.Ops.One, result.Maximum, RangeDataMapper<TData, TOperations>.Ops) : Range);
		}
		return result;
	}

	public IRangeDataMapperCalculator<TData> GetMapperCalculator(Range<TData> range, bool isInverted, TLog logarithmBase)
	{
		range.GuardParam("range").Satisfies(CanAcceptRange(range), "Range is not valid.", new object[0]);
		logarithmBase.GuardParam("logarithmBase").Satisfies(CanAcceptLogarithmBase(logarithmBase), "Logarithm base is not valid.", new object[0]);
		return CreateMapperCalculator(range, isInverted, logarithmBase);
	}

	protected override IRangeDataMapperCalculator<TData> CreateMapperCalculator(Range<TData> range, bool isInverted)
	{
		return CreateMapperCalculator(range, isInverted, LogarithmBase);
	}

	protected override bool TryMapInterval(object interval, out double relativeInterval)
	{
		return TryMapInterval(interval, _opAddition, out relativeInterval);
	}

	private static IRangeDataMapperCalculator<TData> CreateMapperCalculator(Range<TData> range, bool isInverted, TLog logarithmBase)
	{
		return new LogarithmicCalculator(range, isInverted, logarithmBase);
	}

	private static double NearestFactorOf10Above(double val)
	{
		double num = 1.0;
		double num2 = 1.0;
		if (val >= num)
		{
			while (val >= num)
			{
				num = Math.Pow(10.0, num2);
				num2++;
				if (num == double.PositiveInfinity)
				{
					return double.MaxValue;
				}
			}
		}
		else if (val < num)
		{
			while (val < num)
			{
				num = Math.Round(Math.Pow(10.0, 0.0 - num2), 12);
				num2++;
				if (num == 0.0)
				{
					return val;
				}
			}
			num *= 10.0;
		}
		return num;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void LogarithmBaseChanged(TLog oldValue)
	{
		DataMapperChangedEventArgs e = new DataMapperChangedEventArgs("LogarithmBase");
		OnDataMapperChanged(e);
	}

	private static bool IsGreaterThanZero<T, O>(T value, O ops) where O : struct, IOpNumeric<T>, IOpComparison<T>
	{
		T zero = ops.Zero;
		int num = ops.Compare(value, zero);
		return num > 0;
	}

	public LogarithmicRangeDataMapper()
	{
		_privateBackingFieldForProperty_LogarithmBase = _defaultLogarithmBase;
	}
}

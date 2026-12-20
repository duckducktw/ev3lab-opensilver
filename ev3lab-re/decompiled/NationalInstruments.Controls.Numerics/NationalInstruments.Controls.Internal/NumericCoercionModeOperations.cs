using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls.Internal;

internal sealed class NumericCoercionModeOperations<TValue, TOffset, TOperations> : INumericCoercionModeOperations<TValue, TOffset> where TOperations : struct, IDataTypeDescriptor<TValue>, IOpComparison<TValue>, IOpComparison<TOffset>, IOpNumeric<TValue>, IOpNumeric<TOffset>, IOpAddition<TValue, TOffset>, IOpAddition<TOffset, TOffset>, IOpSubtraction<TValue, TOffset>, IOpSubtraction<TOffset, TOffset>, IOpMultiplication<TValue, TOffset>, IOpDivision<TValue, TOffset>, IOpScalarMultiplication<TOffset>
{
	private static readonly string _logCategory = typeof(NumericCoercionMode).Name + " Interval Coercion";

	private static readonly TOperations _ops = default;

	private static readonly TValue _zeroValue = ((IOpNumeric<TValue>)_ops).Zero;

	private static readonly TOffset _zeroOffset = ((IOpNumeric<TOffset>)_ops).Zero;

	private static readonly TOffset _oneOffset = ((IOpNumeric<TOffset>)_ops).One;

	private static readonly IOpContinuous<TValue> _opsContinuous = _ops as IOpContinuous<TValue>;

	public TValue DefaultBasis => _zeroValue;

	public bool IsValidBasis(TValue basis)
	{
		if (_ops.IsDefined(basis))
		{
			return !_ops.IsInfinite(basis);
		}
		return false;
	}

	public TValue CoerceValueToInterval(INumericControl<TValue, TOffset> context, TValue value, TValue intervalBase)
	{
		TOffset interval = context.Interval;
		Range<TValue> actualRange = context.ActualRange;
		TValue minimum = actualRange.Minimum;
		TValue maximum = actualRange.Maximum;
		TOffset positiveRemainder = GetPositiveRemainder(interval, intervalBase);
		Log.Info(_logCategory, "Coercing {0} value '{1}' with interval '{2}' and base '{3}'.", typeof(TValue), value, interval, positiveRemainder);
		TValue basisAdjustedValue = GetBasisAdjustedValue(value, positiveRemainder, interval, out var quotientOffset);
		TValue adjustedQuotient = GetAdjustedQuotient(basisAdjustedValue, interval, quotientOffset);
		TOffset positiveRemainder2 = GetPositiveRemainder(interval, basisAdjustedValue);
		TOffset adjustedOffset = GetAdjustedOffset(interval, positiveRemainder2, basisAdjustedValue);
		TValue value2 = _ops.Add(adjustedQuotient, adjustedOffset);
		TValue minimumQuotient = TruncatedDivide(minimum, interval);
		TValue maximumQuotient = TruncatedDivide(maximum, interval);
		TValue value3 = Clip(minimumQuotient, maximumQuotient, value2);
		return _ops.Add(_ops.Multiply(value3, interval), positiveRemainder);
	}

	private static TValue GetBasisAdjustedValue(TValue value, TOffset basis, TOffset interval, out TOffset quotientOffset)
	{
		TValue val = _ops.Subtract(value, basis);
		if (_ops.Compare(val, value) > 0)
		{
			val = _ops.Add(val, interval);
			quotientOffset = _oneOffset;
		}
		else
		{
			quotientOffset = _zeroOffset;
		}
		return val;
	}

	private static TValue GetAdjustedQuotient(TValue adjustedValue, TOffset interval, TOffset quotientOffset)
	{
		TValue value = TruncatedDivide(adjustedValue, interval);
		return _ops.Subtract(value, quotientOffset);
	}

	private static TValue TruncatedDivide(TValue left, TOffset right)
	{
		TValue val = _ops.Divide(left, right);
		if (_opsContinuous != null)
		{
			val = _opsContinuous.Truncate(val);
		}
		return val;
	}

	private static TOffset GetPositiveRemainder(TOffset interval, TValue value)
	{
		TOffset val = _ops.Remainder(value, interval);
		if (_ops.Compare(val, _zeroOffset) < 0)
		{
			val = _ops.Add(val, interval);
		}
		return val;
	}

	private static TOffset GetOffset(TOffset interval, TOffset remainder)
	{
		TOffset val = _ops.Multiply(interval, 0.5);
		bool flag;
		if (_ops.Compare(val, _zeroOffset) == 0)
		{
			TOffset left = _ops.Multiply(remainder, 2.0);
			flag = _ops.Compare(left, interval) >= 0;
		}
		else
		{
			flag = _ops.Compare(remainder, val) >= 0;
		}
		if (!flag)
		{
			return _zeroOffset;
		}
		return _oneOffset;
	}

	private static TOffset GetAdjustedOffset(TOffset interval, TOffset remainder, TValue value)
	{
		TOffset offset = GetOffset(interval, remainder);
		bool flag = _ops.Compare(value, _zeroValue) >= 0;
		return (_ops.Compare(remainder, _zeroOffset) == 0 || flag) ? offset : _ops.Subtract(offset, _oneOffset);
	}

	private static TValue Clip(TValue minimumQuotient, TValue maximumQuotient, TValue value)
	{
		if (_ops.Compare(minimumQuotient, maximumQuotient) == 0)
		{
			return minimumQuotient;
		}
		return new Range<TValue>(minimumQuotient, maximumQuotient, _ops).Clip(value);
	}
}

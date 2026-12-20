using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls.Internal;

internal sealed class NumericControlOperations<TValue, TOffset, TOperations> : INumericControlOperations<TValue, TOffset> where TOperations : struct, IDataTypeDescriptor<TValue>, IOpComparison<TValue>, IOpComparison<TOffset>, IOpNumeric<TValue>, IOpNumeric<TOffset>, IOpAddition<TValue, TOffset>, IOpSubtraction<TValue, TOffset>
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "Field is used.")]
	private static readonly TOperations _ops = default;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "Field is used.")]
	private static readonly IOpScalarMultiplication<TOffset> _opScalarMultiplication = _ops as IOpScalarMultiplication<TOffset>;

	private static readonly TValue _zeroValue = ((IOpNumeric<TValue>)_ops).Zero;

	private static readonly TOffset _oneOffset = ((IOpNumeric<TOffset>)_ops).One;

	public TValue DefaultValue => _zeroValue;

	public TOffset DefaultInterval => _oneOffset;

	public TValue Increment(TValue value, TOffset increment)
	{
		TValue val = _ops.Add(value, increment);
		if (_ops.Compare(val, value) < 0)
		{
			val = value;
		}
		return val;
	}

	public TValue Decrement(TValue value, TOffset increment)
	{
		TValue val = _ops.Subtract(value, increment);
		if (_ops.Compare(val, value) > 0)
		{
			val = value;
		}
		return val;
	}

	public int Compare(TValue left, TValue right)
	{
		return _ops.Compare(left, right);
	}

	public int Compare(TOffset left, TOffset right)
	{
		return _ops.Compare(left, right);
	}

	public TOffset Difference(TValue left, TValue right)
	{
		return _ops.Difference(left, right);
	}

	public TValue MultipleIncrement(TValue value, TOffset increment, int multiple)
	{
		int num = Math.Abs(multiple);
		Func<TValue, TOffset, TValue> func = ((multiple <= 0) ? new Func<TValue, TOffset, TValue>(Decrement) : new Func<TValue, TOffset, TValue>(Increment));
		if (num <= 1)
		{
			return (multiple == 0) ? value : func(value, increment);
		}
		if (!DirectMultipleIncrement(value, increment, multiple, func, out var incrementedValue))
		{
			return StepwiseMultipleIncrement(value, increment, num, func);
		}
		return incrementedValue;
	}

	[Conditional("DEBUG")]
	private static void DebugGreaterThanZero(TOffset increment)
	{
		_ops.Compare(increment, ((IOpNumeric<TOffset>)_ops).Zero);
	}

	private static bool DirectMultipleIncrement(TValue value, TOffset increment, int multiple, Func<TValue, TOffset, TValue> updateValue, out TValue incrementedValue)
	{
		bool result;
		if (_opScalarMultiplication != null)
		{
			ConversionResult conversionResult = _opScalarMultiplication.TryMultiply(increment, Math.Abs(multiple), out var product);
			incrementedValue = updateValue(value, product);
			bool flag = conversionResult == ConversionResult.Lossless;
			bool flag2 = _ops.Compare(incrementedValue, value) == Math.Sign(multiple);
			result = flag && flag2;
		}
		else
		{
			result = false;
			incrementedValue = value;
		}
		return result;
	}

	private static TValue StepwiseMultipleIncrement(TValue value, TOffset increment, int absoluteMultiple, Func<TValue, TOffset, TValue> updateValue)
	{
		TValue val = value;
		for (int i = 0; i < absoluteMultiple; i++)
		{
			TValue val2 = updateValue(val, increment);
			if (_ops.Compare(val2, val) == 0)
			{
				break;
			}
			val = val2;
		}
		return val;
	}
}

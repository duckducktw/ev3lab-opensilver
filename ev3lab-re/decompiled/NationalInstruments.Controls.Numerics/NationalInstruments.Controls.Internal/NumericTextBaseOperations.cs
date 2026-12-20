using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls.Internal;

internal sealed class NumericTextBaseOperations<TData, TOperations> : INumericTextBaseOperations<TData> where TOperations : struct, IDataTypeDescriptor<TData>, IOpBounded<TData>, IOpComparison<TData>, IOpAddition<TData, TData>, IOpSubtraction<TData, TData>, IOpNumeric<TData>
{
	private static readonly TOperations _ops = default;

	private readonly Range<TData> _defaultRange;

	public Range<TData> DefaultRange => _defaultRange;

	public bool IsContinuousDataType => _ops is IOpContinuous<TData>;

	public NumericTextBaseOperations()
	{
		TData minimum = _ops.MinValue;
		TData val = _ops.MaxValue;
		if ((object)_ops is IOpInfinity<TData> opInfinity)
		{
			val = opInfinity.Infinity;
			if ((object)_ops is IOpSigned<TData> opSigned)
			{
				minimum = opSigned.Negate(val);
			}
		}
		_defaultRange = new Range<TData>(minimum, val, _ops);
	}

	public TData OffsetByOneIfSupported(TData value, bool addOffset)
	{
		TData val;
		if (addOffset)
		{
			val = _ops.Add(value, _ops.One);
			if (_ops.Compare(val, value) < 0)
			{
				val = value;
			}
		}
		else
		{
			val = _ops.Subtract(value, _ops.One);
			if (_ops.Compare(val, value) > 0)
			{
				val = value;
			}
		}
		return val;
	}
}

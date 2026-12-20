using NationalInstruments.Data.Descriptors;

namespace NationalInstruments.Controls.Internal;

internal class NumericRangeHelper<TData>
{
	private readonly IRangedNumeric<TData> _target;

	private bool _rangeChanging;

	private bool _minOrMaxChanging;

	public NumericRangeHelper(IRangedNumeric<TData> target)
	{
		_target = target;
	}

	public void OnRangeChanged()
	{
		if (!_minOrMaxChanging)
		{
			_rangeChanging = true;
			_target.Minimum = _target.Range.Minimum;
			_target.Maximum = _target.Range.Maximum;
			_rangeChanging = false;
		}
	}

	public void OnMinOrMaxChanged()
	{
		if (!_rangeChanging)
		{
			_minOrMaxChanging = true;
			TData minimum = _target.Minimum;
			TData maximum = _target.Maximum;
			if (Range.TryCreate(minimum, maximum, out var range) && !range.IsEmpty)
			{
				_target.Range = range;
			}
			_minOrMaxChanging = false;
		}
	}

	public static bool ValidateMinimumOrMaximum(object value, bool allowInfinity)
	{
		TData value2 = (TData)value;
		IOpComparison<TData> comparer = Default<TData>.Comparer;
		if (allowInfinity || !comparer.IsInfinite(value2))
		{
			return comparer.IsDefined(value2);
		}
		return false;
	}
}

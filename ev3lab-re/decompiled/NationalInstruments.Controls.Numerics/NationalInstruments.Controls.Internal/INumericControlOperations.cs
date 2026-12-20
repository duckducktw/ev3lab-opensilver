namespace NationalInstruments.Controls.Internal;

internal interface INumericControlOperations<TValue, TOffset>
{
	TValue DefaultValue { get; }

	TOffset DefaultInterval { get; }

	TValue Increment(TValue value, TOffset increment);

	TValue Decrement(TValue value, TOffset increment);

	TValue MultipleIncrement(TValue value, TOffset increment, int multiple);

	int Compare(TValue left, TValue right);

	int Compare(TOffset left, TOffset right);

	TOffset Difference(TValue left, TValue right);
}

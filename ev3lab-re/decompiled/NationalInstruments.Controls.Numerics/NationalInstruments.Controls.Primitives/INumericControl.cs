namespace NationalInstruments.Controls.Primitives;

public interface INumericControl<TValue, TOffset>
{
	TValue Value { get; set; }

	TValue CoercedValue { get; }

	Range<TValue> ActualRange { get; }

	TOffset Interval { get; set; }
}

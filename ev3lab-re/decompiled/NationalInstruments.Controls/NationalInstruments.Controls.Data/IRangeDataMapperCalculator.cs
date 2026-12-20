namespace NationalInstruments.Controls.Data;

public interface IRangeDataMapperCalculator<TData>
{
	Range<TData> Range { get; }

	bool IsInverted { get; }

	double Map(TData value);

	bool TryInverseMap(double relativeValue, out TData value);

	TData ShiftByDifference(TData value, TData originalValue, TData shiftedOriginalValue);
}

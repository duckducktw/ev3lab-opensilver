namespace NationalInstruments.Controls.Data;

public interface IRangeDataMapper<TData> : IDataMapper<TData>, IDataMapper
{
	Range<TData> Range { get; set; }

	bool IsInverted { get; set; }

	RangeAdjuster RangeAdjuster { get; set; }

	bool CanAcceptRange(Range<TData> range);

	Range<TData> CoerceRange(Range<TData> range);
}

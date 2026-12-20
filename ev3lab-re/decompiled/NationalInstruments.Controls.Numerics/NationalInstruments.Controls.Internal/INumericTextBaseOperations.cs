namespace NationalInstruments.Controls.Internal;

internal interface INumericTextBaseOperations<TData>
{
	Range<TData> DefaultRange { get; }

	bool IsContinuousDataType { get; }

	TData OffsetByOneIfSupported(TData value, bool addOffset);
}

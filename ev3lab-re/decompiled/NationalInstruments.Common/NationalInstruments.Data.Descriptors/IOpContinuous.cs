namespace NationalInstruments.Data.Descriptors;

public interface IOpContinuous<TData> : IDataTypeDescriptor<TData>
{
	int MaximumRoundDigits { get; }

	TData Ceiling(TData value);

	TData Floor(TData value);

	TData Round(TData value);

	TData Round(TData value, int digits);

	TData Truncate(TData value);
}

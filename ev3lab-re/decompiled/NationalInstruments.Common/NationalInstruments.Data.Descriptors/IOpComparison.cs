namespace NationalInstruments.Data.Descriptors;

public interface IOpComparison<TData> : IDataTypeDescriptor<TData>
{
	int Compare(TData left, TData right);

	bool IsDefined(TData value);

	bool IsInfinite(TData value);
}

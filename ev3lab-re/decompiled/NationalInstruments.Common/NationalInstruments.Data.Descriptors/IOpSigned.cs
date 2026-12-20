namespace NationalInstruments.Data.Descriptors;

public interface IOpSigned<TData> : IDataTypeDescriptor<TData>
{
	TData NegativeOne { get; }

	int Sign(TData value);

	TData Negate(TData value);

	TData AbsoluteValue(TData value);
}

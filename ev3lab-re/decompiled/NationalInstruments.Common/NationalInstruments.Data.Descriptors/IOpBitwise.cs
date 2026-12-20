namespace NationalInstruments.Data.Descriptors;

public interface IOpBitwise<TData> : IDataTypeDescriptor<TData>
{
	int BitCount { get; }

	TData AllBits { get; }

	TData ShiftLeft(TData value, int amount);

	TData ShiftRight(TData value, int amount);

	TData Not(TData value);

	TData And(TData left, TData right);

	TData Or(TData left, TData right);

	TData Xor(TData left, TData right);
}

namespace NationalInstruments.Data.Descriptors;

public interface IOpBounded<TData> : IDataTypeDescriptor<TData>
{
	TData MinValue { get; }

	TData MaxValue { get; }
}

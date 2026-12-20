namespace NationalInstruments.Data.Descriptors;

public interface IOpNumeric<TData> : IDataTypeDescriptor<TData>
{
	TData Zero { get; }

	TData One { get; }

	TData SmallestPositiveValue { get; }
}

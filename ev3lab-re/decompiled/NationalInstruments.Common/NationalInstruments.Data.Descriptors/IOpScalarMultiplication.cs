namespace NationalInstruments.Data.Descriptors;

public interface IOpScalarMultiplication<TData> : IDataTypeDescriptor<TData>
{
	TData Multiply(TData value, double factor);

	ConversionResult TryMultiply(TData value, double factor, out TData product);
}

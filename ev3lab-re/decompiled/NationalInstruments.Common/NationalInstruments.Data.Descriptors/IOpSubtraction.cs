namespace NationalInstruments.Data.Descriptors;

public interface IOpSubtraction<TData, TOffset> : IDataTypeDescriptor<TData>
{
	TData Subtract(TData value, TOffset offset);

	TOffset Difference(TData left, TData right);
}

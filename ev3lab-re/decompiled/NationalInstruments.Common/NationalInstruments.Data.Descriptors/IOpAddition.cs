namespace NationalInstruments.Data.Descriptors;

public interface IOpAddition<TData, TOffset> : IDataTypeDescriptor<TData>
{
	TData Add(TData value, TOffset offset);
}

namespace NationalInstruments.Data.Descriptors;

public interface IOpPower<TData, TLog> : IDataTypeDescriptor<TData>
{
	TLog Base2 { get; }

	TLog BaseE { get; }

	TLog Base10 { get; }

	TLog Logarithm(TLog logBase, TData value);

	TData Power(TLog logBase, TLog power);
}

namespace NationalInstruments.SourceModel.DataTypes;

public sealed class X3SequenceWireDataType
{
	public static IDataType DataType => BuiltinDataType.FromType(typeof(X3SequenceWireDataType));

	private X3SequenceWireDataType()
	{
	}
}

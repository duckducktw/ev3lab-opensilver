namespace NationalInstruments.SourceModel.DataTypes;

public class LargeArrayDataType : BuiltinDataType
{
	public int Dimension { get; private set; }

	public LargeArrayDataType(IDataType elementType, int dimension)
		: base(BuiltinDataType.ToType(elementType).MakeArrayType())
	{
		Dimension = dimension;
	}

	public override int GetArrayRank()
	{
		return Dimension;
	}
}

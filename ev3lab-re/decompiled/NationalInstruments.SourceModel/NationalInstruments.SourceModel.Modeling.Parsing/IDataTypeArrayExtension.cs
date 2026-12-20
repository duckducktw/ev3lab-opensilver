using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public static class IDataTypeArrayExtension
{
	public static IDataType GetInnerTypeIfExists(this IDataType type)
	{
		if (type == null)
		{
			return null;
		}
		if (!type.IsArray)
		{
			return type;
		}
		return type.GetElementType();
	}
}

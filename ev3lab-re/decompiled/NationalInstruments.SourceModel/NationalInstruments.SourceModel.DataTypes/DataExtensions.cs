using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.DataTypes;

public static class DataExtensions
{
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static IDataType GetDataType(this object data)
	{
		if (data is IData)
		{
			return ((IData)data).DataType;
		}
		return BuiltinDataType.FromType(data.GetType());
	}
}

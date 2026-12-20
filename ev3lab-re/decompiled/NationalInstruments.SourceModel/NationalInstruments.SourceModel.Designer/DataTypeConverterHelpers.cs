using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
public static class DataTypeConverterHelpers
{
	public static IDataType ConvertObjectToIDataType(object value)
	{
		IDataType dataType = value as IDataType;
		if (dataType == null)
		{
			if (value is IData data)
			{
				dataType = data.DataType;
			}
			else if (value is Type type)
			{
				dataType = BuiltinDataType.FromType(type);
			}
		}
		return dataType;
	}
}

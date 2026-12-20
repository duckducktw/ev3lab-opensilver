using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal static class EphemeralDataTypeHelper
{
	public static bool IsEphemeral(this IDataType type)
	{
		if (type == null)
		{
			return false;
		}
		if (type is EphemeralDataType)
		{
			return true;
		}
		if (type.IsArray)
		{
			return type.GetElementType().IsEphemeral();
		}
		return false;
	}
}

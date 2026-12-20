using System.Linq;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

public static class CompareDataTypes
{
	public static CopyCompareResult CompareTypesForCopy(IDataType sourceType, IDataType destinationType)
	{
		if (sourceType.Equals(destinationType))
		{
			return CopyCompareResult.Identical;
		}
		if (sourceType.IsNumeric() && destinationType.IsNumeric())
		{
			return CopyCompareResult.ConversionRequired;
		}
		if (sourceType.IsArray && destinationType.IsArray)
		{
			if (sourceType.GetArrayRank() == destinationType.GetArrayRank())
			{
				return CompareTypesForCopy(sourceType.GetElementType(), destinationType.GetElementType());
			}
			return CopyCompareResult.DimensionConflict;
		}
		if (destinationType.Equals(BuiltinDataType.Object))
		{
			return CopyCompareResult.UpcastRequired;
		}
		if (sourceType.IsSubclassOf(destinationType) || (destinationType.IsInterface && Enumerable.Contains(sourceType.GetInterfaces(), destinationType)))
		{
			return CopyCompareResult.UpcastRequired;
		}
		if (ImplicitConversionExists(sourceType, destinationType))
		{
			return CopyCompareResult.ConversionRequired;
		}
		return CopyCompareResult.TypeConflict;
	}

	public static bool ImplicitConversionExists(IDataType sourceType, IDataType destinationType)
	{
		MethodInfo[] methods = sourceType.CompiledType.GetMethods();
		foreach (MethodInfo methodInfo in methods)
		{
			if (methodInfo.Name == "op_Implicit" && (object)methodInfo.ReturnType == destinationType.CompiledType && methodInfo.GetParameters().Length == 1 && (object)methodInfo.GetParameters()[0].ParameterType == sourceType.CompiledType)
			{
				return true;
			}
		}
		MethodInfo[] methods2 = destinationType.CompiledType.GetMethods();
		foreach (MethodInfo methodInfo2 in methods2)
		{
			if (methodInfo2.Name == "op_Implicit" && (object)methodInfo2.ReturnType == destinationType.CompiledType && methodInfo2.GetParameters().Length == 1 && (object)methodInfo2.GetParameters()[0].ParameterType == sourceType.CompiledType)
			{
				return true;
			}
		}
		return false;
	}
}

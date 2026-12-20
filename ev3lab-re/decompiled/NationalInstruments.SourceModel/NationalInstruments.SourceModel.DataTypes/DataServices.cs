using System;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

public static class DataServices
{
	public static MethodInfo FindConversionBetweenTypes(IDataType sourceDataType, IDataType destinationDataType)
	{
		MethodInfo result = null;
		Type compiledType = sourceDataType.CompiledType;
		Type compiledType2 = destinationDataType.CompiledType;
		Type type = compiledType;
		while ((object)type != typeof(object))
		{
			MethodInfo[] methods = compiledType2.GetMethods();
			foreach (MethodInfo methodInfo in methods)
			{
				if (methodInfo.Name == "op_Implicit" && (object)methodInfo.ReturnType == compiledType2 && methodInfo.GetParameters().Length == 1 && (object)methodInfo.GetParameters()[0].ParameterType == type)
				{
					return methodInfo;
				}
				if (methodInfo.Name == "op_Explicit" && (object)methodInfo.ReturnType == compiledType2 && methodInfo.GetParameters().Length == 1 && (object)methodInfo.GetParameters()[0].ParameterType == type)
				{
					result = methodInfo;
				}
			}
			MethodInfo[] methods2 = type.GetMethods();
			foreach (MethodInfo methodInfo2 in methods2)
			{
				if (methodInfo2.Name == "op_Implicit" && (object)methodInfo2.ReturnType == compiledType2 && methodInfo2.GetParameters().Length == 1 && (object)methodInfo2.GetParameters()[0].ParameterType == type)
				{
					return methodInfo2;
				}
				if (methodInfo2.Name == "op_Explicit" && (object)methodInfo2.ReturnType == compiledType2 && methodInfo2.GetParameters().Length == 1 && (object)methodInfo2.GetParameters()[0].ParameterType == type)
				{
					result = methodInfo2;
				}
			}
			type = type.BaseType;
		}
		return result;
	}

	public static object CopyData(object source)
	{
		return new CopyData(source).Result;
	}

	public static object ConvertData(object source, IDataType destinationType)
	{
		return new ConvertData(destinationType, source).Result;
	}
}

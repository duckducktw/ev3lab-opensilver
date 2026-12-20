using System;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public static class TypeExtensionMethods
{
	public static Type CreateArrayDataType(this Type elementType, int rank)
	{
		Type result = null;
		if ((object)elementType != null)
		{
			result = ((rank <= 1) ? elementType.MakeArrayType() : elementType.MakeArrayType(rank));
		}
		return result;
	}
}

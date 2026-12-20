using System;

namespace NationalInstruments.LabVIEW.VI.Design;

public static class GenericTypeHelper
{
	public static Type[] GetGenericArgsUsedToConstructType(Type type)
	{
		Type type2 = type;
		while ((object)type2 != null && !type2.IsGenericType)
		{
			type2 = type2.BaseType;
		}
		Type[] result = null;
		if ((object)type2 != null)
		{
			result = type2.GetGenericArguments();
		}
		return result;
	}

	public static bool TypeInheritsFromAnyGenericDefinition(Type type, params Type[] genericTypeDefinitions)
	{
		Type type2 = type;
		while ((object)type2 != null)
		{
			if (type2.IsGenericType)
			{
				Type genericTypeDefinition = type2.GetGenericTypeDefinition();
				for (int i = 0; i < genericTypeDefinitions.Length; i++)
				{
					if ((object)genericTypeDefinition == genericTypeDefinitions[i])
					{
						return true;
					}
				}
			}
			type2 = type2.BaseType;
		}
		return false;
	}
}

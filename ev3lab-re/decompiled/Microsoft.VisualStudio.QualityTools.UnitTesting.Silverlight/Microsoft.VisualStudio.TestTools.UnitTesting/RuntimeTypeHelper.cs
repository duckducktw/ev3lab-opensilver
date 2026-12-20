using System;
using System.Reflection;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

internal class RuntimeTypeHelper
{
	internal static bool CompareMethodSigAndName(MethodBase m1, MethodBase m2)
	{
		ParameterInfo[] parameters = m1.GetParameters();
		ParameterInfo[] parameters2 = m2.GetParameters();
		if (parameters.Length != parameters2.Length)
		{
			return false;
		}
		int num = parameters.Length;
		for (int i = 0; i < num; i++)
		{
			if ((object)parameters[i].ParameterType != parameters2[i].ParameterType)
			{
				return false;
			}
		}
		return true;
	}

	internal static int GetHierarchyDepth(Type t)
	{
		int num = 0;
		Type type = t;
		do
		{
			num++;
			type = type.BaseType;
		}
		while ((object)type != null);
		return num;
	}

	internal static MethodBase FindMostDerivedNewSlotMeth(MethodBase[] match, int cMatches)
	{
		int num = 0;
		MethodBase result = null;
		for (int i = 0; i < cMatches; i++)
		{
			int hierarchyDepth = GetHierarchyDepth(match[i].DeclaringType);
			if (hierarchyDepth == num)
			{
				throw new AmbiguousMatchException();
			}
			if (hierarchyDepth > num)
			{
				num = hierarchyDepth;
				result = match[i];
			}
		}
		return result;
	}

	internal static MethodBase SelectMethod(BindingFlags bindingAttr, MethodBase[] match, Type[] types, ParameterModifier[] modifiers)
	{
		Type[] array = new Type[types.Length];
		for (int i = 0; i < types.Length; i++)
		{
			array[i] = types[i].UnderlyingSystemType;
		}
		types = array;
		if (match == null || match.Length == 0)
		{
			throw new ArgumentException("match");
		}
		int num = 0;
		for (int i = 0; i < match.Length; i++)
		{
			ParameterInfo[] parameters = match[i].GetParameters();
			if (parameters.Length != types.Length)
			{
				continue;
			}
			int j;
			for (j = 0; j < types.Length; j++)
			{
				Type parameterType = parameters[j].ParameterType;
				if (parameterType.ContainsGenericParameters)
				{
					if (parameterType.IsArray != types[j].IsArray)
					{
						break;
					}
				}
				else if ((object)parameterType != types[j] && (object)parameterType != typeof(object) && !parameterType.IsAssignableFrom(types[j]))
				{
					break;
				}
			}
			if (j == types.Length)
			{
				match[num++] = match[i];
			}
		}
		switch (num)
		{
		case 0:
			return null;
		case 1:
			return match[0];
		default:
		{
			int num2 = 0;
			bool flag = false;
			int[] array2 = new int[types.Length];
			for (int i = 0; i < types.Length; i++)
			{
				array2[i] = i;
			}
			for (int i = 1; i < num; i++)
			{
				switch (FindMostSpecificMethod(match[num2], array2, null, match[i], array2, null, types, null))
				{
				case 0:
					flag = true;
					break;
				case 2:
					num2 = i;
					flag = false;
					num2 = i;
					break;
				}
			}
			if (flag)
			{
				throw new AmbiguousMatchException();
			}
			return match[num2];
		}
		}
	}

	internal static int FindMostSpecificMethod(MethodBase m1, int[] paramOrder1, Type paramArrayType1, MethodBase m2, int[] paramOrder2, Type paramArrayType2, Type[] types, object[] args)
	{
		int num = FindMostSpecific(m1.GetParameters(), paramOrder1, paramArrayType1, m2.GetParameters(), paramOrder2, paramArrayType2, types, args);
		if (num != 0)
		{
			return num;
		}
		if (CompareMethodSigAndName(m1, m2))
		{
			int hierarchyDepth = GetHierarchyDepth(m1.DeclaringType);
			int hierarchyDepth2 = GetHierarchyDepth(m2.DeclaringType);
			if (hierarchyDepth == hierarchyDepth2)
			{
				return 0;
			}
			if (hierarchyDepth < hierarchyDepth2)
			{
				return 2;
			}
			return 1;
		}
		return 0;
	}

	internal static int FindMostSpecific(ParameterInfo[] p1, int[] paramOrder1, Type paramArrayType1, ParameterInfo[] p2, int[] paramOrder2, Type paramArrayType2, Type[] types, object[] args)
	{
		if ((object)paramArrayType1 != null && (object)paramArrayType2 == null)
		{
			return 2;
		}
		if ((object)paramArrayType2 != null && (object)paramArrayType1 == null)
		{
			return 1;
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < types.Length; i++)
		{
			if (args != null && args[i] == Type.Missing)
			{
				continue;
			}
			Type type = (((object)paramArrayType1 == null || paramOrder1[i] < p1.Length - 1) ? p1[paramOrder1[i]].ParameterType : paramArrayType1);
			Type type2 = (((object)paramArrayType2 == null || paramOrder2[i] < p2.Length - 1) ? p2[paramOrder2[i]].ParameterType : paramArrayType2);
			if ((object)type != type2 && !type.ContainsGenericParameters && !type2.ContainsGenericParameters)
			{
				switch (FindMostSpecificType(type, type2, types[i]))
				{
				case 0:
					return 0;
				case 1:
					flag = true;
					break;
				case 2:
					flag2 = true;
					break;
				}
			}
		}
		if (flag == flag2)
		{
			if (!flag && p1.Length != p2.Length && args != null)
			{
				if (p1.Length == args.Length)
				{
					return 1;
				}
				if (p2.Length == args.Length)
				{
					return 2;
				}
			}
			return 0;
		}
		if (!flag)
		{
			return 2;
		}
		return 1;
	}

	internal static int FindMostSpecificType(Type c1, Type c2, Type t)
	{
		if ((object)c1 == c2)
		{
			return 0;
		}
		if ((object)c1 == t)
		{
			return 1;
		}
		if ((object)c2 == t)
		{
			return 2;
		}
		if (c1.IsByRef || c2.IsByRef)
		{
			if (c1.IsByRef && c2.IsByRef)
			{
				c1 = c1.GetElementType();
				c2 = c2.GetElementType();
			}
			else if (c1.IsByRef)
			{
				if ((object)c1.GetElementType() == c2)
				{
					return 2;
				}
				c1 = c1.GetElementType();
			}
			else
			{
				if ((object)c2.GetElementType() == c1)
				{
					return 1;
				}
				c2 = c2.GetElementType();
			}
		}
		bool flag;
		bool flag2;
		if (c1.IsPrimitive && c2.IsPrimitive)
		{
			flag = true;
			flag2 = true;
		}
		else
		{
			flag = c1.IsAssignableFrom(c2);
			flag2 = c2.IsAssignableFrom(c1);
		}
		if (flag == flag2)
		{
			return 0;
		}
		if (flag)
		{
			return 2;
		}
		return 1;
	}
}

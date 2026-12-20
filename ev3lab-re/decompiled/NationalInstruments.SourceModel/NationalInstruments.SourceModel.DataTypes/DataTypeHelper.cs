using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.DataTypes;

public static class DataTypeHelper
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "num", Justification = "TODO")]
	public static IDataType MakeArrayOrScalar(this IDataType baseType, int numDimensions)
	{
		if (numDimensions < 0)
		{
			throw new ArgumentOutOfRangeException("numDimensions", "NumDimensions cannot be negative, but is " + numDimensions);
		}
		if (numDimensions == 0)
		{
			return baseType;
		}
		if (numDimensions == 1)
		{
			return baseType.MakeArrayDataType();
		}
		if (numDimensions > 32)
		{
			return new LargeArrayDataType(baseType, numDimensions);
		}
		return baseType.MakeArrayDataType(numDimensions);
	}

	public static bool IsCluster(this IDataType type)
	{
		if (type.IsValueType)
		{
			return type.GetInterface("ICluster") != null;
		}
		return false;
	}

	public static bool IsValueClass(this IDataType type)
	{
		if (type.IsClass)
		{
			return type.GetInterface("IValueClass") != null;
		}
		return false;
	}

	public static bool IsDataflowValueType(this IDataType type)
	{
		if (!type.IsValueType && !type.IsArray && type != BuiltinDataType.String)
		{
			return type.IsValueClass();
		}
		return true;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "clusterType", Justification = "TODO")]
	public static IEnumerable<IDataType> GetClusterElements(this IDataType clusterType)
	{
		throw new NotImplementedException();
	}
}

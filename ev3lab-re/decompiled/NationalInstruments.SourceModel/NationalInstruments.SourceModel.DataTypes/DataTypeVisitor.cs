using System;

namespace NationalInstruments.SourceModel.DataTypes;

public abstract class DataTypeVisitor
{
	public static VisitorTypeClass GetTypeClass(IDataType type)
	{
		if (type.IsNumeric())
		{
			return VisitorTypeClass.Numeric;
		}
		if (type == BuiltinDataType.Boolean)
		{
			return VisitorTypeClass.Boolean;
		}
		if (type == BuiltinDataType.String)
		{
			return VisitorTypeClass.String;
		}
		if (type.IsArray)
		{
			return VisitorTypeClass.Array;
		}
		if (type.IsCluster)
		{
			return VisitorTypeClass.Cluster;
		}
		if (type.IsValueType)
		{
			return VisitorTypeClass.Value;
		}
		if (type.IsDataflowValueType())
		{
			return VisitorTypeClass.ValueClass;
		}
		if (type.IsClass || type.IsInterface)
		{
			return VisitorTypeClass.Class;
		}
		throw new NotSupportedException("Unexpected type: " + type.FullName);
	}

	protected virtual void DispatchToType(IDataType type)
	{
		VisitorTypeClass typeClass = GetTypeClass(type);
		switch (typeClass)
		{
		case VisitorTypeClass.Numeric:
			VisitNumeric(type);
			break;
		case VisitorTypeClass.Boolean:
			VisitBool(type);
			break;
		case VisitorTypeClass.String:
			VisitString(type);
			break;
		case VisitorTypeClass.Array:
			VisitArray(type);
			break;
		case VisitorTypeClass.Cluster:
			VisitCluster(type);
			break;
		case VisitorTypeClass.Value:
			VisitValue(type);
			break;
		case VisitorTypeClass.ValueClass:
			VisitValueClass(type);
			break;
		case VisitorTypeClass.Class:
			VisitClass(type);
			break;
		default:
			throw new NotSupportedException("Unexpected type class: " + typeClass);
		}
	}

	protected virtual void VisitType(IDataType type)
	{
	}

	protected virtual void VisitNumeric(IDataType type)
	{
		VisitType(type);
	}

	protected virtual void VisitBool(IDataType type)
	{
		VisitType(type);
	}

	protected virtual void VisitString(IDataType type)
	{
		VisitType(type);
	}

	protected virtual void VisitArray(IDataType type)
	{
		DispatchToType(type.GetElementType());
	}

	protected virtual void VisitCluster(IDataType type)
	{
		foreach (IDataType clusterElement in type.GetClusterElements())
		{
			DispatchToType(clusterElement);
		}
	}

	protected virtual void VisitValue(IDataType type)
	{
		VisitType(type);
	}

	protected virtual void VisitValueClass(IDataType type)
	{
		VisitType(type);
	}

	protected virtual void VisitClass(IDataType type)
	{
		VisitType(type);
	}
}

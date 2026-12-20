using System;
using System.Collections.Generic;

namespace NationalInstruments.SourceModel.DataTypes;

public class DataTypeDualVisitor
{
	protected virtual void DispatchToType(IDataType type1, IDataType type2)
	{
		VisitorTypeClass typeClass = DataTypeVisitor.GetTypeClass(type1);
		if (typeClass != DataTypeVisitor.GetTypeClass(type2))
		{
			VisitMismatch(type1, type2);
			return;
		}
		switch (typeClass)
		{
		case VisitorTypeClass.Numeric:
			VisitNumeric(type1, type2);
			break;
		case VisitorTypeClass.Boolean:
			VisitBool(type1, type2);
			break;
		case VisitorTypeClass.String:
			VisitString(type1, type2);
			break;
		case VisitorTypeClass.Array:
			VisitArray(type1, type2);
			break;
		case VisitorTypeClass.Cluster:
			VisitCluster(type1, type2);
			break;
		case VisitorTypeClass.Value:
			VisitValue(type1, type2);
			break;
		case VisitorTypeClass.ValueClass:
			VisitValueClass(type1, type2);
			break;
		case VisitorTypeClass.Class:
			VisitClass(type1, type2);
			break;
		default:
			throw new NotSupportedException("Unexpected type class: " + typeClass);
		}
	}

	protected virtual void VisitMismatch(IDataType type1, IDataType type2)
	{
	}

	protected virtual void VisitIdentical(IDataType type1, IDataType type2)
	{
	}

	protected virtual void VisitNumeric(IDataType type1, IDataType type2)
	{
		VisitMismatch(type1, type2);
	}

	protected virtual void VisitBool(IDataType type1, IDataType type2)
	{
		VisitMismatch(type1, type2);
	}

	protected virtual void VisitString(IDataType type1, IDataType type2)
	{
		VisitMismatch(type1, type2);
	}

	protected virtual void VisitArray(IDataType type1, IDataType type2)
	{
		DispatchToType(type1.GetElementType(), type2.GetElementType());
	}

	protected virtual void VisitCluster(IDataType type1, IDataType type2)
	{
		IEnumerator<IDataType> enumerator = type1.GetClusterElements().GetEnumerator();
		IEnumerator<IDataType> enumerator2 = type2.GetClusterElements().GetEnumerator();
		while (enumerator.MoveNext() && enumerator2.MoveNext())
		{
			DispatchToType(enumerator.Current, enumerator2.Current);
		}
	}

	protected virtual void VisitValue(IDataType type1, IDataType type2)
	{
		VisitMismatch(type1, type2);
	}

	protected virtual void VisitValueClass(IDataType type1, IDataType type2)
	{
		VisitMismatch(type1, type2);
	}

	protected virtual void VisitClass(IDataType type1, IDataType type2)
	{
		VisitMismatch(type1, type2);
	}
}

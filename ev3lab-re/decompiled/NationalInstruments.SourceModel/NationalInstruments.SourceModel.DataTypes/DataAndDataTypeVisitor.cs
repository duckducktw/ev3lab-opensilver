using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.DataTypes;

public abstract class DataAndDataTypeVisitor
{
	protected virtual void DispatchToType(IDataType type, object data)
	{
		IDataType typeFromData = GetTypeFromData(data);
		VisitorTypeClass typeClass = DataTypeVisitor.GetTypeClass(type);
		VisitorTypeClass visitorTypeClass;
		if (data == null && !type.IsValueType)
		{
			visitorTypeClass = typeClass;
		}
		else
		{
			visitorTypeClass = ((!type.IsAssignableFrom(typeFromData)) ? DataTypeVisitor.GetTypeClass(typeFromData) : typeClass);
		}
		if (typeClass != visitorTypeClass)
		{
			VisitMismatch(type, data);
			return;
		}
		switch (typeClass)
		{
		case VisitorTypeClass.Numeric:
			VisitNumeric(type, data);
			break;
		case VisitorTypeClass.Boolean:
			VisitBool(type, data);
			break;
		case VisitorTypeClass.String:
			VisitString(type, data);
			break;
		case VisitorTypeClass.Array:
			VisitArray(type, data);
			break;
		case VisitorTypeClass.Cluster:
			VisitCluster(type, data);
			break;
		case VisitorTypeClass.Value:
			VisitValue(type, data);
			break;
		case VisitorTypeClass.ValueClass:
			VisitValueClass(type, data);
			break;
		case VisitorTypeClass.Class:
			VisitClass(type, data);
			break;
		default:
			throw new NotSupportedException("Unexpected type class: " + typeClass);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	protected IDataType GetTypeFromData(object data)
	{
		if (data == null)
		{
			return BuiltinDataType.Object;
		}
		return data.GetDataType();
	}

	protected virtual void VisitMismatch(IDataType type, object data)
	{
	}

	protected virtual void VisitNumeric(IDataType type, object data)
	{
		VisitMismatch(type, data);
	}

	protected virtual void VisitBool(IDataType type, object data)
	{
		VisitMismatch(type, data);
	}

	protected virtual void VisitString(IDataType type, object data)
	{
		VisitMismatch(type, data);
	}

	protected virtual void VisitArray(IDataType type, object data)
	{
		if (data == null)
		{
			return;
		}
		foreach (object item in (Array)data)
		{
			DispatchToType(type.GetElementType(), item);
		}
	}

	protected virtual void VisitCluster(IDataType type, object data)
	{
		throw new NotImplementedException();
	}

	protected virtual void VisitValue(IDataType type, object data)
	{
		VisitMismatch(type, data);
	}

	protected virtual void VisitValueClass(IDataType type, object data)
	{
		VisitMismatch(type, data);
	}

	protected virtual void VisitClass(IDataType type, object data)
	{
		VisitMismatch(type, data);
	}
}

using System;

namespace NationalInstruments.SourceModel.DataTypes;

public abstract class DataVisitor
{
	protected virtual void DispatchToType(object data)
	{
		VisitorTypeClass visitorTypeClass = ((data == null) ? VisitorTypeClass.Class : DataTypeVisitor.GetTypeClass(data.GetDataType()));
		switch (visitorTypeClass)
		{
		case VisitorTypeClass.Numeric:
			VisitNumeric(data);
			break;
		case VisitorTypeClass.Boolean:
			VisitBool(data);
			break;
		case VisitorTypeClass.String:
			VisitString(data);
			break;
		case VisitorTypeClass.Array:
			VisitArray(data);
			break;
		case VisitorTypeClass.Cluster:
			VisitCluster(data);
			break;
		case VisitorTypeClass.Value:
			VisitValue(data);
			break;
		case VisitorTypeClass.ValueClass:
			VisitValueClass(data);
			break;
		case VisitorTypeClass.Class:
			VisitClass(data);
			break;
		default:
			throw new NotSupportedException("Unexpected type class: " + visitorTypeClass);
		}
	}

	protected virtual void VisitData(object data)
	{
	}

	protected virtual void VisitNumeric(object data)
	{
		VisitData(data);
	}

	protected virtual void VisitBool(object data)
	{
		VisitData(data);
	}

	protected virtual void VisitString(object data)
	{
		VisitData(data);
	}

	protected virtual void VisitArray(object data)
	{
		Array array = data as Array;
		foreach (object item in array)
		{
			DispatchToType(item);
		}
	}

	protected virtual void VisitCluster(object data)
	{
		throw new NotImplementedException();
	}

	protected virtual void VisitValue(object data)
	{
		VisitData(data);
	}

	protected virtual void VisitValueClass(object data)
	{
		VisitData(data);
	}

	protected virtual void VisitClass(object data)
	{
		VisitData(data);
	}
}

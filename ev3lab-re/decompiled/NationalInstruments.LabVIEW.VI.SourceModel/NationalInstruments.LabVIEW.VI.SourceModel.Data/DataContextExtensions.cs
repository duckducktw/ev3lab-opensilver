using System;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Data;

public static class DataContextExtensions
{
	public static IEditDataContext ToEditDataContext(this IDataContext dataContext)
	{
		return new DataContextWrapper(dataContext);
	}

	public static void CopyMatchingFrom(this IDataContext destination, IEditDataContext source)
	{
		if (destination != null && source != null)
		{
			destination.ToEditDataContext().CopyMatchingFrom(source);
		}
	}

	public static void CopyMatchingFrom(this IEditDataContext destination, IDataContext source)
	{
		if (destination != null && source != null)
		{
			destination.CopyMatchingFrom(source.ToEditDataContext());
		}
	}

	public static void CopyMatchingFrom(this IDataContext destination, IDataContext source)
	{
		if (destination != null && source != null)
		{
			destination.ToEditDataContext().CopyMatchingFrom(source.ToEditDataContext());
		}
	}

	public static void CopyMatchingFrom(this IEditDataContext destination, IEditDataContext source)
	{
		if (destination == null || source == null)
		{
			return;
		}
		foreach (string propertyName in destination.PropertyNames)
		{
			IDataType propertyType = source.GetPropertyType(propertyName);
			if (propertyType == null)
			{
				continue;
			}
			IDataType propertyType2 = destination.GetPropertyType(propertyName);
			object obj = source.GetPropertyValue(propertyName);
			try
			{
				if (propertyType != propertyType2)
				{
					obj = DataServices.ConvertData(obj, propertyType2);
				}
				destination.SetPropertyValue(propertyName, obj);
			}
			catch (ArgumentException)
			{
			}
		}
	}
}

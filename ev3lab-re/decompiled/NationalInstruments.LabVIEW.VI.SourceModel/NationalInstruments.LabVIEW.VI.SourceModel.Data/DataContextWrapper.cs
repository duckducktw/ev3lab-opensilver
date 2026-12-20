using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Data;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class DataContextWrapper : IEditDataContext
{
	private IDataContext _wrappedDataContext;

	private IDataType _wrappedDataContextType;

	public IEnumerable<string> PropertyNames => from property in _wrappedDataContextType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
		where property.CanRead && property.CanWrite
		select property.MemberName;

	internal DataContextWrapper(IDataContext context)
	{
		_wrappedDataContext = context;
		_wrappedDataContextType = context.GetDataType();
	}

	public IDataType GetPropertyType(string propertyName)
	{
		return _wrappedDataContextType.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public)?.PropertyType;
	}

	public object GetPropertyValue(string propertyName)
	{
		Type type = _wrappedDataContext.GetType();
		return type.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public)?.GetValue(_wrappedDataContext, new object[0]);
	}

	public void SetPropertyValue(string propertyName, object value)
	{
		Type type = _wrappedDataContext.GetType();
		type.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public)?.SetValue(_wrappedDataContext, value, new object[0]);
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.DataTypes;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class BuiltinPropertyInfo : IPropertyInfo, IMemberInfo, IQualifiedObject
{
	private static Dictionary<PropertyInfo, BuiltinPropertyInfo> _properties = new Dictionary<PropertyInfo, BuiltinPropertyInfo>();

	private PropertyInfo _propertyInfo;

	public PropertyAttributes Attributes => _propertyInfo.Attributes;

	public PropertyInfo CompiledProperty => _propertyInfo;

	public bool CanRead => _propertyInfo.CanRead;

	public bool CanWrite => _propertyInfo.CanWrite;

	public bool IsCompiled => true;

	public bool IsSpecialName => _propertyInfo.IsSpecialName;

	public IDataType PropertyType => BuiltinDataType.FromType(_propertyInfo.PropertyType);

	public IDataType DeclaringType => BuiltinDataType.FromType(_propertyInfo.DeclaringType);

	public MemberTypes MemberType => _propertyInfo.MemberType;

	public string MemberName => _propertyInfo.Name;

	public IDataType ReflectedType => BuiltinDataType.FromType(_propertyInfo.DeclaringType);

	public QualifiedName Name
	{
		get
		{
			return new QualifiedName(MemberName);
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public IQualifiedScope ParentScope => (IQualifiedScope)BuiltinDataType.FromType(_propertyInfo.ReflectedType);

	public static IPropertyInfo FromPropertyInfo(PropertyInfo propertyInfo)
	{
		if ((object)propertyInfo == null)
		{
			return null;
		}
		if (_properties.TryGetValue(propertyInfo, out var value))
		{
			return value;
		}
		value = new BuiltinPropertyInfo(propertyInfo);
		_properties[propertyInfo] = value;
		return value;
	}

	private BuiltinPropertyInfo(PropertyInfo propertyInfo)
	{
		_propertyInfo = propertyInfo;
	}

	public IMethodInfo[] GetAccessors()
	{
		MethodInfo[] accessors = _propertyInfo.GetAccessors();
		IMethodInfo[] array = new IMethodInfo[accessors.Length];
		for (int i = 0; i < accessors.Length; i++)
		{
			array[i] = BuiltinMethodInfo.FromMethodInfo(accessors[i]);
		}
		return array;
	}

	public IMethodInfo[] GetAccessors(bool nonPublic)
	{
		MethodInfo[] accessors = _propertyInfo.GetAccessors(nonPublic);
		IMethodInfo[] array = new IMethodInfo[accessors.Length];
		for (int i = 0; i < accessors.Length; i++)
		{
			array[i] = BuiltinMethodInfo.FromMethodInfo(accessors[i]);
		}
		return array;
	}

	public IMethodInfo GetGetMethod()
	{
		return BuiltinMethodInfo.FromMethodInfo(_propertyInfo.GetGetMethod());
	}

	public IMethodInfo GetGetMethod(bool nonPublic)
	{
		return BuiltinMethodInfo.FromMethodInfo(_propertyInfo.GetGetMethod(nonPublic));
	}

	public IParameterInfo[] GetIndexParameters()
	{
		ParameterInfo[] indexParameters = _propertyInfo.GetIndexParameters();
		IParameterInfo[] array = new BuiltinParameterInfo[indexParameters.Length];
		for (int i = 0; i < indexParameters.Length; i++)
		{
			array[i] = BuiltinParameterInfo.FromParameterInfo(indexParameters[i], retval: false);
		}
		return array;
	}

	public IMethodInfo GetSetMethod()
	{
		return BuiltinMethodInfo.FromMethodInfo(_propertyInfo.GetSetMethod());
	}

	public IMethodInfo GetSetMethod(bool nonPublic)
	{
		return BuiltinMethodInfo.FromMethodInfo(_propertyInfo.GetSetMethod(nonPublic));
	}

	public object[] GetCustomAttributes(bool inherit)
	{
		return _propertyInfo.GetCustomAttributes(inherit);
	}

	public object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return _propertyInfo.GetCustomAttributes(attributeType, inherit);
	}

	public bool IsDefined(Type attributeType, bool inherit)
	{
		return _propertyInfo.IsDefined(attributeType, inherit);
	}
}

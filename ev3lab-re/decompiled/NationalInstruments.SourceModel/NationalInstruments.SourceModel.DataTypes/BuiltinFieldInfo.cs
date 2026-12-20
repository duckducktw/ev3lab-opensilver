using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class BuiltinFieldInfo : IFieldInfo, IMemberInfo
{
	private FieldInfo _fieldInfo;

	private static Dictionary<FieldInfo, BuiltinFieldInfo> _fieldInfos = new Dictionary<FieldInfo, BuiltinFieldInfo>();

	public FieldAttributes Attributes => _fieldInfo.Attributes;

	public FieldInfo CompiledField => _fieldInfo;

	public IDataType FieldType => BuiltinDataType.FromType(_fieldInfo.FieldType);

	public bool IsAssembly => _fieldInfo.IsAssembly;

	public bool IsCompiled => true;

	public bool IsFamily => _fieldInfo.IsFamily;

	public bool IsFamilyAndAssembly => _fieldInfo.IsFamilyAndAssembly;

	public bool IsFamilyOrAssembly => _fieldInfo.IsFamilyOrAssembly;

	public bool IsInitOnly => _fieldInfo.IsInitOnly;

	public bool IsLiteral => _fieldInfo.IsLiteral;

	public bool IsNotSerialized => _fieldInfo.IsNotSerialized;

	public bool IsPinvokeImpl => _fieldInfo.IsPinvokeImpl;

	public bool IsPrivate => _fieldInfo.IsPrivate;

	public bool IsPublic => _fieldInfo.IsPublic;

	public bool IsSpecialName => _fieldInfo.IsSpecialName;

	public bool IsStatic => _fieldInfo.IsStatic;

	public IDataType DeclaringType => BuiltinDataType.FromType(_fieldInfo.DeclaringType);

	public MemberTypes MemberType => _fieldInfo.MemberType;

	public string MemberName => _fieldInfo.Name;

	public IDataType ReflectedType => BuiltinDataType.FromType(_fieldInfo.ReflectedType);

	private BuiltinFieldInfo(FieldInfo fieldInfo)
	{
		_fieldInfo = fieldInfo;
	}

	public static IFieldInfo FromFieldInfo(FieldInfo fieldInfo)
	{
		if ((object)fieldInfo == null)
		{
			return null;
		}
		if (_fieldInfos.TryGetValue(fieldInfo, out var value))
		{
			return value;
		}
		value = new BuiltinFieldInfo(fieldInfo);
		_fieldInfos[fieldInfo] = value;
		return value;
	}

	public IDataType[] GetOptionalCustomModifiers()
	{
		throw new NotImplementedException();
	}

	public object GetRawConstantValue()
	{
		throw new NotImplementedException();
	}

	public IDataType[] GetRequiredCustomModifiers()
	{
		throw new NotImplementedException();
	}

	public object[] GetCustomAttributes(bool inherit)
	{
		return _fieldInfo.GetCustomAttributes(inherit);
	}

	public object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return _fieldInfo.GetCustomAttributes(attributeType, inherit);
	}

	public bool IsDefined(Type attributeType, bool inherit)
	{
		return _fieldInfo.IsDefined(attributeType, inherit);
	}
}

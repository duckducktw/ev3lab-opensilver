using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using NationalInstruments.SourceModel.Design;

namespace NationalInstruments.SourceModel.DataTypes;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class BuiltinParameterInfo : IParameterInfo
{
	private static Dictionary<ParameterInfo, BuiltinParameterInfo> _parameters = new Dictionary<ParameterInfo, BuiltinParameterInfo>();

	private ParameterInfo _parameterInfo;

	private bool _retval;

	public ParameterAttributes Attributes => _parameterInfo.Attributes;

	public object DefaultValue => _parameterInfo.DefaultValue;

	public bool IsIn => (_parameterInfo.Attributes & ParameterAttributes.In) == ParameterAttributes.In;

	public bool IsLcid => false;

	public bool IsOptional => _parameterInfo.IsOptional;

	public bool IsOut => _parameterInfo.IsOut;

	public bool IsRetval => _retval;

	public IMemberInfo Member => BuiltinDataType.WrapMember(_parameterInfo.Member);

	public string Name
	{
		get
		{
			ParameterAttribute parameterAttribute = ((!_retval) ? (_parameterInfo.GetCustomAttributes(typeof(ParameterAttribute), inherit: false).FirstOrDefault() as ParameterAttribute) : (_parameterInfo.Member.GetCustomAttributes(typeof(ParameterAttribute), inherit: false).FirstOrDefault() as ParameterAttribute));
			if (parameterAttribute != null)
			{
				return parameterAttribute.Name;
			}
			if (!string.IsNullOrEmpty(_parameterInfo.Name))
			{
				return _parameterInfo.Name;
			}
			if (_retval)
			{
				return "return";
			}
			return "arg" + _parameterInfo.Position.ToString(CultureInfo.InvariantCulture);
		}
	}

	public IDataType ParameterType => BuiltinDataType.FromType(_parameterInfo.ParameterType);

	public int Position => _parameterInfo.Position;

	public object RawDefaultValue => null;

	public static IParameterInfo FromParameterInfo(ParameterInfo parameterInfo, bool retval)
	{
		if (_parameters.TryGetValue(parameterInfo, out var value))
		{
			return value;
		}
		value = new BuiltinParameterInfo(parameterInfo, retval);
		_parameters[parameterInfo] = value;
		return value;
	}

	private BuiltinParameterInfo(ParameterInfo parameterInfo, bool retval)
	{
		_parameterInfo = parameterInfo;
		_retval = retval;
	}

	public object[] GetCustomAttributes(bool inherit)
	{
		return _parameterInfo.GetCustomAttributes(inherit);
	}

	public object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return _parameterInfo.GetCustomAttributes(attributeType, inherit);
	}

	public IDataType[] GetOptionalCustomModifiers()
	{
		return null;
	}

	public IDataType[] GetRequiredCustomModifiers()
	{
		return null;
	}

	public bool IsDefined(Type attributeType, bool inherit)
	{
		return _parameterInfo.IsDefined(attributeType, inherit);
	}
}

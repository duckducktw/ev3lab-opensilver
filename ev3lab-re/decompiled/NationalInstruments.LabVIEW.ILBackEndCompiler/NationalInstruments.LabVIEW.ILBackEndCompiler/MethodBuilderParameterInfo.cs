using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class MethodBuilderParameterInfo : IParameterInfo
{
	private IDataType _parameterType;

	public ParameterAttributes Attributes
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public object DefaultValue => null;

	public bool IsIn
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public bool IsLcid
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public bool IsOptional
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public bool IsOut => false;

	public bool IsRetval
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public IMemberInfo Member
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string Name
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public IDataType ParameterType => _parameterType;

	public int Position
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public object RawDefaultValue
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	internal MethodBuilderParameterInfo(IDataType parameterType)
	{
		_parameterType = parameterType;
	}

	public object[] GetCustomAttributes(bool inherit)
	{
		throw new NotImplementedException();
	}

	public object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		throw new NotImplementedException();
	}

	public IDataType[] GetOptionalCustomModifiers()
	{
		throw new NotImplementedException();
	}

	public IDataType[] GetRequiredCustomModifiers()
	{
		throw new NotImplementedException();
	}

	public bool IsDefined(Type attributeType, bool inherit)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

public class MethodBuilderInfo : IMethodInfo, IMethodBase, IMemberInfo
{
	private MethodBuilder _methodBuilder;

	private IList<IDataType> _parameterTypes;

	public IParameterInfo ReturnParameter => new MethodBuilderParameterInfo(ReturnType);

	public IDataType ReturnType => BuiltinDataType.FromType(_methodBuilder.ReturnType);

	public ICustomAttributeProvider ReturnTypeCustomAttributes => _methodBuilder.ReturnTypeCustomAttributes;

	public MethodAttributes Attributes => _methodBuilder.Attributes;

	public CallingConventions CallingConvention => _methodBuilder.CallingConvention;

	public MethodBase CompiledMethod => _methodBuilder;

	public bool ContainsGenericParameters => _methodBuilder.ContainsGenericParameters;

	public bool IsAbstract => _methodBuilder.IsAbstract;

	public bool IsAssembly => _methodBuilder.IsAssembly;

	public bool IsCompiled => false;

	public bool IsConstructor => _methodBuilder.IsConstructor;

	public bool IsFamily => _methodBuilder.IsFamily;

	public bool IsFamilyAndAssembly => _methodBuilder.IsFamilyAndAssembly;

	public bool IsFamilyOrAssembly => _methodBuilder.IsFamilyOrAssembly;

	public bool IsFinal => _methodBuilder.IsFinal;

	public bool IsGenericMethod => _methodBuilder.IsGenericMethod;

	public bool IsGenericMethodDefinition => _methodBuilder.IsGenericMethodDefinition;

	public bool IsHideBySig => _methodBuilder.IsHideBySig;

	public bool IsPrivate => _methodBuilder.IsPrivate;

	public bool IsPublic => _methodBuilder.IsPublic;

	public bool IsSpecialName => _methodBuilder.IsSpecialName;

	public bool IsStatic => _methodBuilder.IsStatic;

	public bool IsVirtual => _methodBuilder.IsVirtual;

	public bool IsVirtualInstrument => false;

	public IDataType DeclaringType => BuiltinDataType.FromType(_methodBuilder.DeclaringType);

	public MemberTypes MemberType => _methodBuilder.MemberType;

	public string MemberName => _methodBuilder.Name;

	public IDataType ReflectedType => BuiltinDataType.FromType(_methodBuilder.ReflectedType);

	internal MethodBuilderInfo(MethodBuilder methodBuilder, IList<IDataType> parameterTypes)
	{
		_methodBuilder = methodBuilder;
		_parameterTypes = parameterTypes;
	}

	public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
	{
		_methodBuilder.SetCustomAttribute(customBuilder);
	}

	public IMethodInfo GetBaseDefinition()
	{
		throw new NotImplementedException();
	}

	public IMethodInfo GetGenericMethodDefinition()
	{
		throw new NotImplementedException();
	}

	public IMethodInfo MakeGenericMethod(params IDataType[] typeArguments)
	{
		throw new NotImplementedException();
	}

	public IDataType[] GetGenericArguments()
	{
		throw new NotImplementedException();
	}

	public MethodImplAttributes GetMethodImplementationFlags()
	{
		return _methodBuilder.GetMethodImplementationFlags();
	}

	public IParameterInfo[] GetParameters()
	{
		MethodBuilderParameterInfo[] array = new MethodBuilderParameterInfo[_parameterTypes.Count];
		for (int i = 0; i < _parameterTypes.Count; i++)
		{
			array[i] = new MethodBuilderParameterInfo(_parameterTypes[i]);
		}
		return array;
	}

	public object[] GetCustomAttributes(bool inherit)
	{
		return _methodBuilder.GetCustomAttributes(inherit);
	}

	public object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return _methodBuilder.GetCustomAttributes(attributeType, inherit);
	}

	public bool IsDefined(Type attributeType, bool inherit)
	{
		return _methodBuilder.IsDefined(attributeType, inherit);
	}
}

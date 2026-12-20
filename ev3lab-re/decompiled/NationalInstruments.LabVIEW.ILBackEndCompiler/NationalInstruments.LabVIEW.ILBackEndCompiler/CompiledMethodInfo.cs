using System;
using System.Reflection;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

public class CompiledMethodInfo : IMethodInfo, IMethodBase, IMemberInfo
{
	private IMethodInfo _originalMethodInfo;

	private MethodInfo _compiledMethodInfo;

	public IMemberInfo OriginalMethodInfo => _originalMethodInfo;

	public IParameterInfo ReturnParameter => _originalMethodInfo.ReturnParameter;

	public IDataType ReturnType => _originalMethodInfo.ReturnType;

	public ICustomAttributeProvider ReturnTypeCustomAttributes => _originalMethodInfo.ReturnTypeCustomAttributes;

	public MethodAttributes Attributes => _originalMethodInfo.Attributes;

	public CallingConventions CallingConvention => _originalMethodInfo.CallingConvention;

	public MethodBase CompiledMethod => _compiledMethodInfo;

	public bool ContainsGenericParameters => _originalMethodInfo.ContainsGenericParameters;

	public bool IsAbstract => _originalMethodInfo.IsAbstract;

	public bool IsAssembly => _originalMethodInfo.IsAssembly;

	public bool IsCompiled => (object)_compiledMethodInfo != null;

	public bool IsConstructor => _originalMethodInfo.IsConstructor;

	public bool IsFamily => _originalMethodInfo.IsFamily;

	public bool IsFamilyAndAssembly => _originalMethodInfo.IsFamilyAndAssembly;

	public bool IsFamilyOrAssembly => _originalMethodInfo.IsFamilyOrAssembly;

	public bool IsFinal => _originalMethodInfo.IsFinal;

	public bool IsGenericMethod => _originalMethodInfo.IsGenericMethod;

	public bool IsGenericMethodDefinition => _originalMethodInfo.IsGenericMethodDefinition;

	public bool IsHideBySig => _originalMethodInfo.IsHideBySig;

	public bool IsPrivate => _originalMethodInfo.IsPrivate;

	public bool IsPublic => _originalMethodInfo.IsPublic;

	public bool IsSpecialName => _originalMethodInfo.IsSpecialName;

	public bool IsStatic => _originalMethodInfo.IsStatic;

	public bool IsVirtual => _originalMethodInfo.IsVirtual;

	public bool IsVirtualInstrument => _originalMethodInfo.IsVirtualInstrument;

	public IDataType DeclaringType => _originalMethodInfo.DeclaringType;

	public MemberTypes MemberType => _originalMethodInfo.MemberType;

	public string MemberName => _originalMethodInfo.MemberName;

	public IDataType ReflectedType => _originalMethodInfo.ReflectedType;

	public CompiledMethodInfo(IMethodInfo methodInfo)
	{
		_originalMethodInfo = methodInfo;
	}

	public void UpdateCompiledMethodInfo(MethodInfo methodInfo)
	{
		_compiledMethodInfo = methodInfo;
	}

	public IMethodInfo GetBaseDefinition()
	{
		return _originalMethodInfo.GetBaseDefinition();
	}

	public IMethodInfo GetGenericMethodDefinition()
	{
		return _originalMethodInfo.GetGenericMethodDefinition();
	}

	public IMethodInfo MakeGenericMethod(params IDataType[] typeArguments)
	{
		return _originalMethodInfo.MakeGenericMethod(typeArguments);
	}

	public IDataType[] GetGenericArguments()
	{
		return _originalMethodInfo.GetGenericArguments();
	}

	public MethodImplAttributes GetMethodImplementationFlags()
	{
		return _originalMethodInfo.GetMethodImplementationFlags();
	}

	public IParameterInfo[] GetParameters()
	{
		return _originalMethodInfo.GetParameters();
	}

	public object[] GetCustomAttributes(bool inherit)
	{
		return _originalMethodInfo.GetCustomAttributes(inherit);
	}

	public object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return _originalMethodInfo.GetCustomAttributes(attributeType, inherit);
	}

	public bool IsDefined(Type attributeType, bool inherit)
	{
		return _originalMethodInfo.IsDefined(attributeType, inherit);
	}
}

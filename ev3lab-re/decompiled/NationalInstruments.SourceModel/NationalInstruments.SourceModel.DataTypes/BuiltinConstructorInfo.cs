using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using NationalInstruments.SourceModel.Design;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.DataTypes;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Builtin", Justification = "TODO")]
public class BuiltinConstructorInfo : IConstructorInfo, IMethodBase, IMemberInfo, IQualifiedObject
{
	private ConstructorInfo _constructorInfo;

	private static Dictionary<ConstructorInfo, BuiltinConstructorInfo> _constructors = new Dictionary<ConstructorInfo, BuiltinConstructorInfo>();

	public MethodAttributes Attributes => _constructorInfo.Attributes;

	public CallingConventions CallingConvention => _constructorInfo.CallingConvention;

	public MethodBase CompiledMethod => _constructorInfo;

	public bool ContainsGenericParameters => _constructorInfo.ContainsGenericParameters;

	public bool IsAbstract => _constructorInfo.IsAbstract;

	public bool IsAssembly => _constructorInfo.IsAssembly;

	public bool IsConstructor => _constructorInfo.IsConstructor;

	public bool IsCompiled => true;

	public bool IsFamily => _constructorInfo.IsFamily;

	public bool IsFamilyAndAssembly => _constructorInfo.IsFamilyAndAssembly;

	public bool IsFamilyOrAssembly => _constructorInfo.IsFamilyOrAssembly;

	public bool IsFinal => _constructorInfo.IsFinal;

	public bool IsGenericMethod => _constructorInfo.IsGenericMethod;

	public bool IsGenericMethodDefinition => _constructorInfo.IsGenericMethodDefinition;

	public bool IsHideBySig => _constructorInfo.IsHideBySig;

	public bool IsPrivate => _constructorInfo.IsPrivate;

	public bool IsPublic => _constructorInfo.IsPublic;

	public bool IsSpecialName => _constructorInfo.IsSpecialName;

	public bool IsStatic => _constructorInfo.IsStatic;

	public bool IsVirtual => _constructorInfo.IsVirtual;

	public bool IsVirtualInstrument => _constructorInfo.IsDefined(typeof(VirtualInstrumentAttribute), inherit: true);

	public IDataType DeclaringType => BuiltinDataType.FromType(_constructorInfo.DeclaringType);

	public MemberTypes MemberType => _constructorInfo.MemberType;

	public string MemberName => DeclaringType.MemberName;

	public IDataType ReflectedType => BuiltinDataType.FromType(_constructorInfo.ReflectedType);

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

	public IQualifiedScope ParentScope => (IQualifiedScope)BuiltinDataType.FromType(_constructorInfo.ReflectedType);

	public static IConstructorInfo FromConstructorInfo(ConstructorInfo constructorInfo)
	{
		if ((object)constructorInfo == null)
		{
			return null;
		}
		if (_constructors.TryGetValue(constructorInfo, out var value))
		{
			return value;
		}
		value = new BuiltinConstructorInfo(constructorInfo);
		_constructors[constructorInfo] = value;
		return value;
	}

	private BuiltinConstructorInfo(ConstructorInfo constructorInfo)
	{
		_constructorInfo = constructorInfo;
	}

	public IDataType[] GetGenericArguments()
	{
		return BuiltinDataType.FromTypes(_constructorInfo.GetGenericArguments());
	}

	public MethodImplAttributes GetMethodImplementationFlags()
	{
		return _constructorInfo.GetMethodImplementationFlags();
	}

	public IParameterInfo[] GetParameters()
	{
		ParameterInfo[] parameters = _constructorInfo.GetParameters();
		IParameterInfo[] array = new BuiltinParameterInfo[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			array[i] = BuiltinParameterInfo.FromParameterInfo(parameters[i], retval: false);
		}
		return array;
	}

	public object[] GetCustomAttributes(bool inherit)
	{
		return _constructorInfo.GetCustomAttributes(inherit);
	}

	public object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return _constructorInfo.GetCustomAttributes(attributeType, inherit);
	}

	public bool IsDefined(Type attributeType, bool inherit)
	{
		return _constructorInfo.IsDefined(attributeType, inherit);
	}
}

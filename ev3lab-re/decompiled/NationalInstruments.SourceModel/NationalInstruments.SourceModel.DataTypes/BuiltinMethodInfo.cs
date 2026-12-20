using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using NationalInstruments.SourceModel.Design;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.DataTypes;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Builtin", Justification = "TODO")]
public sealed class BuiltinMethodInfo : IMethodInfo, IMethodBase, IMemberInfo, IQualifiedObject
{
	private static Dictionary<MethodInfo, BuiltinMethodInfo> _methodInfoMapping;

	private MethodInfo _methodInfo;

	private bool _isVI;

	private bool _isVIKnown;

	public IParameterInfo ReturnParameter => BuiltinParameterInfo.FromParameterInfo(_methodInfo.ReturnParameter, retval: true);

	public IDataType ReturnType => BuiltinDataType.FromType(_methodInfo.ReturnType);

	public ICustomAttributeProvider ReturnTypeCustomAttributes => _methodInfo.ReturnTypeCustomAttributes;

	public MethodAttributes Attributes => _methodInfo.Attributes;

	public CallingConventions CallingConvention => _methodInfo.CallingConvention;

	public MethodBase CompiledMethod => _methodInfo;

	public bool ContainsGenericParameters => _methodInfo.ContainsGenericParameters;

	public bool IsAbstract => _methodInfo.IsAbstract;

	public bool IsAssembly => _methodInfo.IsAssembly;

	public bool IsConstructor => _methodInfo.IsConstructor;

	public bool IsCompiled => true;

	public bool IsFamily => _methodInfo.IsFamily;

	public bool IsFamilyAndAssembly => _methodInfo.IsFamilyAndAssembly;

	public bool IsFamilyOrAssembly => _methodInfo.IsFamilyOrAssembly;

	public bool IsFinal => _methodInfo.IsFinal;

	public bool IsGenericMethod => _methodInfo.IsGenericMethod;

	public bool IsGenericMethodDefinition => _methodInfo.IsGenericMethodDefinition;

	public bool IsHideBySig => _methodInfo.IsHideBySig;

	public bool IsPrivate => _methodInfo.IsPrivate;

	public bool IsPublic => _methodInfo.IsPublic;

	public bool IsSpecialName => _methodInfo.IsSpecialName;

	public bool IsStatic => _methodInfo.IsStatic;

	public bool IsVirtual => _methodInfo.IsVirtual;

	public bool IsVirtualInstrument
	{
		get
		{
			if (!_isVIKnown)
			{
				_isVI = _methodInfo.IsDefined(typeof(VirtualInstrumentAttribute), inherit: true);
				_isVIKnown = true;
			}
			return _isVI;
		}
	}

	public IDataType DeclaringType => BuiltinDataType.FromType(_methodInfo.DeclaringType);

	public MemberTypes MemberType => _methodInfo.MemberType;

	public string MemberName
	{
		get
		{
			if (IsVirtualInstrument)
			{
				return VirtualInstrumentName.ToString();
			}
			return _methodInfo.Name;
		}
	}

	public IDataType ReflectedType => BuiltinDataType.FromType(_methodInfo.ReflectedType);

	public QualifiedName Name
	{
		get
		{
			if (IsVirtualInstrument)
			{
				return VirtualInstrumentName;
			}
			return new QualifiedName(MemberName);
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public IQualifiedScope ParentScope => (IQualifiedScope)BuiltinDataType.FromType(_methodInfo.ReflectedType);

	private QualifiedName VirtualInstrumentName
	{
		get
		{
			if (Attribute.GetCustomAttribute(_methodInfo, typeof(VirtualInstrumentAttribute), inherit: true) is VirtualInstrumentAttribute virtualInstrumentAttribute)
			{
				return QualifiedName.Parse(virtualInstrumentAttribute.Name);
			}
			return null;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static BuiltinMethodInfo()
	{
		_methodInfoMapping = new Dictionary<MethodInfo, BuiltinMethodInfo>();
	}

	private BuiltinMethodInfo(MethodInfo methodInfo)
	{
		_methodInfo = methodInfo;
	}

	public static IMethodInfo FromMethodInfo(MethodInfo methodInfo)
	{
		if ((object)methodInfo == null)
		{
			return null;
		}
		if (_methodInfoMapping.TryGetValue(methodInfo, out var value))
		{
			return value;
		}
		value = new BuiltinMethodInfo(methodInfo);
		_methodInfoMapping[methodInfo] = value;
		return value;
	}

	public IMethodInfo GetBaseDefinition()
	{
		return new BuiltinMethodInfo(_methodInfo.GetBaseDefinition());
	}

	public IMethodInfo GetGenericMethodDefinition()
	{
		return FromMethodInfo(_methodInfo.GetGenericMethodDefinition());
	}

	public IMethodInfo MakeGenericMethod(params IDataType[] typeArguments)
	{
		return new BuiltinMethodInfo(_methodInfo.MakeGenericMethod(BuiltinDataType.ToTypes(typeArguments)));
	}

	public IDataType[] GetGenericArguments()
	{
		return BuiltinDataType.FromTypes(_methodInfo.GetGenericArguments());
	}

	public MethodImplAttributes GetMethodImplementationFlags()
	{
		return _methodInfo.GetMethodImplementationFlags();
	}

	public IParameterInfo[] GetParameters()
	{
		ParameterInfo[] parameters = _methodInfo.GetParameters();
		IParameterInfo[] array = new BuiltinParameterInfo[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			array[i] = BuiltinParameterInfo.FromParameterInfo(parameters[i], retval: false);
		}
		return array;
	}

	public object[] GetCustomAttributes(bool inherit)
	{
		return _methodInfo.GetCustomAttributes(inherit);
	}

	public object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return _methodInfo.GetCustomAttributes(attributeType, inherit);
	}

	public bool IsDefined(Type attributeType, bool inherit)
	{
		return _methodInfo.IsDefined(attributeType, inherit);
	}
}

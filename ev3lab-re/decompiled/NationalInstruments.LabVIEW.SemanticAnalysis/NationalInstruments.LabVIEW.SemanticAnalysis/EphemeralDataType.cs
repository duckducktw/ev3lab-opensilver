using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class EphemeralDataType : IDataType, IMemberInfo
{
	public static readonly EphemeralDataType Void = new EphemeralDataType(BuiltinDataType.Void);

	private IDataType _wrappedType;

	public IDataType ConcreteType => MakeUnephemeral(_wrappedType);

	public string AssemblyFullName => _wrappedType.AssemblyFullName;

	public TypeAttributes Attributes => _wrappedType.Attributes;

	public IDataType BaseType => MakeEphemeral(_wrappedType.BaseType);

	public Type CompiledType => _wrappedType.CompiledType;

	public string FullName => _wrappedType.FullName;

	public Guid GUID => _wrappedType.GUID;

	public GenericParameterAttributes GenericParameterAttributes => _wrappedType.GenericParameterAttributes;

	public int GenericParameterPosition => _wrappedType.GenericParameterPosition;

	public bool HasElementType => _wrappedType.HasElementType;

	public bool IsAbstract => _wrappedType.IsAbstract;

	public bool IsAnsiClass => _wrappedType.IsAnsiClass;

	public bool IsArray => _wrappedType.IsArray;

	public bool IsAutoClass => _wrappedType.IsAutoClass;

	public bool IsAutoLayout => _wrappedType.IsAutoLayout;

	public bool IsByRef => _wrappedType.IsByRef;

	public bool IsCOMObject => _wrappedType.IsCOMObject;

	public bool IsClass => _wrappedType.IsClass;

	public bool IsCluster => _wrappedType.IsCluster;

	public bool IsCompiled => _wrappedType.IsCompiled;

	public bool IsContextful => _wrappedType.IsContextful;

	public bool IsEnum => _wrappedType.IsEnum;

	public bool IsExplicitLayout => _wrappedType.IsExplicitLayout;

	public bool IsGenericParameter => _wrappedType.IsGenericParameter;

	public bool IsGenericType => _wrappedType.IsGenericType;

	public bool IsGenericTypeDefinition => _wrappedType.IsGenericTypeDefinition;

	public bool IsImport => _wrappedType.IsImport;

	public bool IsInterface => _wrappedType.IsInterface;

	public bool IsLayoutSequential => _wrappedType.IsLayoutSequential;

	public bool IsLibrary => _wrappedType.IsLibrary;

	public bool IsMarshalByRef => _wrappedType.IsMarshalByRef;

	public bool IsNestedAssembly => _wrappedType.IsNestedAssembly;

	public bool IsNestedFamANDAssem => _wrappedType.IsNestedFamANDAssem;

	public bool IsNestedFamORAssem => _wrappedType.IsNestedFamORAssem;

	public bool IsNestedFamily => _wrappedType.IsNestedFamily;

	public bool IsNestedPrivate => _wrappedType.IsNestedPrivate;

	public bool IsNestedPublic => _wrappedType.IsNestedPublic;

	public bool IsNotPublic => _wrappedType.IsNotPublic;

	public bool IsPointer => _wrappedType.IsPointer;

	public bool IsPrimitive => _wrappedType.IsPrimitive;

	public bool IsPublic => _wrappedType.IsPublic;

	public bool IsSealed => _wrappedType.IsSealed;

	public bool IsSerializable => _wrappedType.IsSerializable;

	public bool IsSpecialName => _wrappedType.IsSpecialName;

	public bool IsTypeDefinition => _wrappedType.IsTypeDefinition;

	public bool IsUnicodeClass => _wrappedType.IsUnicodeClass;

	public bool IsValueType => _wrappedType.IsValueType;

	public string Namespace => _wrappedType.Namespace;

	public TypeCode TypeCode => _wrappedType.TypeCode;

	public IDataType TypeDefinitionDataType => _wrappedType.TypeDefinitionDataType;

	public IConstructorInfo TypeInitializer => _wrappedType.TypeInitializer;

	public IDataType DeclaringType => _wrappedType.DeclaringType;

	public string MemberName => _wrappedType.MemberName;

	public MemberTypes MemberType => _wrappedType.MemberType;

	public IDataType ReflectedType => _wrappedType.ReflectedType;

	public static EphemeralDataType MakeEphemeral(IDataType concreteType)
	{
		if (concreteType == null)
		{
			throw new ArgumentNullException("concreteType");
		}
		if (concreteType is EphemeralDataType result)
		{
			return result;
		}
		return new EphemeralDataType(concreteType);
	}

	public static IDataType MakeUnephemeral(IDataType ephemeralType)
	{
		if (ephemeralType is EphemeralDataType ephemeralDataType)
		{
			return ephemeralDataType.ConcreteType;
		}
		if (ephemeralType.IsArray)
		{
			return MakeUnephemeral(ephemeralType.GetElementType()).MakeArrayDataType(ephemeralType.GetArrayRank());
		}
		return ephemeralType;
	}

	protected EphemeralDataType(IDataType concreteType)
	{
		_wrappedType = concreteType;
	}

	public object CreateDefaultValue()
	{
		return _wrappedType.CreateDefaultValue();
	}

	public bool Equals(IDataType o)
	{
		return _wrappedType.Equals(o);
	}

	public int GetArrayRank()
	{
		return _wrappedType.GetArrayRank();
	}

	public IConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, IDataType[] types, ParameterModifier[] modifiers)
	{
		return _wrappedType.GetConstructor(bindingAttr, binder, callConvention, types, modifiers);
	}

	public IConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
	{
		return _wrappedType.GetConstructors(bindingAttr);
	}

	public IMemberInfo[] GetDefaultMembers()
	{
		return _wrappedType.GetDefaultMembers();
	}

	public IDataType GetElementType()
	{
		return MakeEphemeral(_wrappedType.GetElementType());
	}

	public IEventInfo GetEvent(string name, BindingFlags bindingAttr)
	{
		return _wrappedType.GetEvent(name, bindingAttr);
	}

	public IEventInfo[] GetEvents(BindingFlags bindingAttr)
	{
		return _wrappedType.GetEvents(bindingAttr);
	}

	public IFieldInfo GetField(string name, BindingFlags bindingAttr)
	{
		return _wrappedType.GetField(name, bindingAttr);
	}

	public IFieldInfo[] GetFields(BindingFlags bindingAttr)
	{
		return _wrappedType.GetFields(bindingAttr);
	}

	public IDataType[] GetGenericArguments()
	{
		return _wrappedType.GetGenericArguments();
	}

	public IDataType[] GetGenericParameterConstraints()
	{
		return _wrappedType.GetGenericParameterConstraints();
	}

	public IDataType GetGenericTypeDefinition()
	{
		return _wrappedType.GetGenericTypeDefinition();
	}

	public IDataType GetInterface(string name, bool ignoreCase)
	{
		return _wrappedType.GetInterface(name, ignoreCase);
	}

	public InterfaceMapping GetInterfaceMap(IDataType interfaceType)
	{
		return _wrappedType.GetInterfaceMap(interfaceType);
	}

	public IDataType[] GetInterfaces()
	{
		return _wrappedType.GetInterfaces();
	}

	public IMemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
	{
		return _wrappedType.GetMember(name, type, bindingAttr);
	}

	public IMemberInfo[] GetMembers(BindingFlags bindingAttr)
	{
		return _wrappedType.GetMembers(bindingAttr);
	}

	public IMethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, IDataType[] types, ParameterModifier[] modifiers)
	{
		return _wrappedType.GetMethod(name, bindingAttr, binder, callConvention, types, modifiers);
	}

	public IMethodInfo[] GetMethods(BindingFlags bindingAttr)
	{
		return _wrappedType.GetMethods(bindingAttr);
	}

	public IDataType GetNestedType(string name, BindingFlags bindingAttr)
	{
		return _wrappedType.GetNestedType(name, bindingAttr);
	}

	public IDataType[] GetNestedTypes(BindingFlags bindingAttr)
	{
		return _wrappedType.GetNestedTypes(bindingAttr);
	}

	public IPropertyInfo[] GetProperties(BindingFlags bindingAttr)
	{
		return _wrappedType.GetProperties(bindingAttr);
	}

	public IPropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, IDataType returnType, IDataType[] types, ParameterModifier[] modifiers)
	{
		return _wrappedType.GetProperty(name, bindingAttr, binder, returnType, types, modifiers);
	}

	public bool IsAssignableFrom(IDataType c)
	{
		return _wrappedType.IsAssignableFrom(c);
	}

	public bool IsInstanceOfType(object o)
	{
		return _wrappedType.IsInstanceOfType(o);
	}

	public bool IsSubclassOf(IDataType c)
	{
		return _wrappedType.IsSubclassOf(c);
	}

	public IDataType MakeArrayDataType(int rank)
	{
		return MakeEphemeral(_wrappedType.MakeArrayDataType(rank));
	}

	public IDataType MakeArrayDataType()
	{
		return MakeEphemeral(_wrappedType.MakeArrayDataType());
	}

	public IDataType MakeByRefDataType()
	{
		return MakeEphemeral(_wrappedType.MakeByRefDataType());
	}

	public IDataType MakePointerDataType()
	{
		return MakeEphemeral(_wrappedType.MakePointerDataType());
	}

	public object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return _wrappedType.GetCustomAttributes(attributeType, inherit);
	}

	public object[] GetCustomAttributes(bool inherit)
	{
		return _wrappedType.GetCustomAttributes(inherit);
	}

	public bool IsDefined(Type attributeType, bool inherit)
	{
		return _wrappedType.IsDefined(attributeType, inherit);
	}
}

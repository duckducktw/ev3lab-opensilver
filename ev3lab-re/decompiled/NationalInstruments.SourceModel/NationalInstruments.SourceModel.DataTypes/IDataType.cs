using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

public interface IDataType : IMemberInfo
{
	string AssemblyFullName { get; }

	TypeAttributes Attributes { get; }

	IDataType BaseType { get; }

	Type CompiledType { get; }

	string FullName { get; }

	GenericParameterAttributes GenericParameterAttributes { get; }

	int GenericParameterPosition { get; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "GUID", Justification = "TODO")]
	Guid GUID { get; }

	bool HasElementType { get; }

	bool IsAbstract { get; }

	bool IsAnsiClass { get; }

	bool IsArray { get; }

	bool IsAutoClass { get; }

	bool IsAutoLayout { get; }

	bool IsByRef { get; }

	bool IsClass { get; }

	bool IsCluster { get; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "COM", Justification = "TODO")]
	bool IsCOMObject { get; }

	bool IsCompiled { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Contextful", Justification = "TODO")]
	bool IsContextful { get; }

	bool IsEnum { get; }

	bool IsExplicitLayout { get; }

	bool IsGenericParameter { get; }

	bool IsGenericType { get; }

	bool IsGenericTypeDefinition { get; }

	bool IsImport { get; }

	bool IsInterface { get; }

	bool IsLayoutSequential { get; }

	bool IsLibrary { get; }

	bool IsMarshalByRef { get; }

	bool IsNestedAssembly { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Fam", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "AND", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Assem", Justification = "TODO")]
	bool IsNestedFamANDAssem { get; }

	bool IsNestedFamily { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Assem", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Fam", Justification = "TODO")]
	bool IsNestedFamORAssem { get; }

	bool IsNestedPrivate { get; }

	bool IsNestedPublic { get; }

	bool IsNotPublic { get; }

	bool IsPointer { get; }

	bool IsPrimitive { get; }

	bool IsPublic { get; }

	bool IsSealed { get; }

	bool IsSerializable { get; }

	bool IsSpecialName { get; }

	bool IsTypeDefinition { get; }

	bool IsUnicodeClass { get; }

	bool IsValueType { get; }

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Namespace", Justification = "TODO")]
	string Namespace { get; }

	TypeCode TypeCode { get; }

	IDataType TypeDefinitionDataType { get; }

	IConstructorInfo TypeInitializer { get; }

	new bool Equals(object other);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "o", Justification = "TODO")]
	bool Equals(IDataType o);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	int GetArrayRank();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, IDataType[] types, ParameterModifier[] modifiers);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IConstructorInfo[] GetConstructors(BindingFlags bindingAttr);

	IMemberInfo[] GetDefaultMembers();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	IDataType GetElementType();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IEventInfo GetEvent(string name, BindingFlags bindingAttr);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IEventInfo[] GetEvents(BindingFlags bindingAttr);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IFieldInfo GetField(string name, BindingFlags bindingAttr);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IFieldInfo[] GetFields(BindingFlags bindingAttr);

	IDataType[] GetGenericArguments();

	IDataType[] GetGenericParameterConstraints();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	IDataType GetGenericTypeDefinition();

	IDataType GetInterface(string name, bool ignoreCase);

	InterfaceMapping GetInterfaceMap(IDataType interfaceType);

	IDataType[] GetInterfaces();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IMemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IMemberInfo[] GetMembers(BindingFlags bindingAttr);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IMethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, IDataType[] types, ParameterModifier[] modifiers);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IMethodInfo[] GetMethods(BindingFlags bindingAttr);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IDataType GetNestedType(string name, BindingFlags bindingAttr);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IDataType[] GetNestedTypes(BindingFlags bindingAttr);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IPropertyInfo[] GetProperties(BindingFlags bindingAttr);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Attr", Justification = "TODO")]
	IPropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, IDataType returnType, IDataType[] types, ParameterModifier[] modifiers);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "c", Justification = "TODO")]
	bool IsAssignableFrom(IDataType c);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "o", Justification = "TODO")]
	bool IsInstanceOfType(object o);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "c", Justification = "TODO")]
	bool IsSubclassOf(IDataType c);

	IDataType MakeArrayDataType();

	IDataType MakeArrayDataType(int rank);

	IDataType MakeByRefDataType();

	IDataType MakePointerDataType();

	object CreateDefaultValue();
}

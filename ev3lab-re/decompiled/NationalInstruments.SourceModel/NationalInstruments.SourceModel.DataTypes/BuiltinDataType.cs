using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using NationalInstruments.SourceModel.Design;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.DataTypes;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Builtin", Justification = "TODO")]
public class BuiltinDataType : IDataType, IMemberInfo, IQualifiedScope, IQualifiedObject
{
	private Type _type;

	private LibraryAttribute _libraryAttribute;

	private bool _isLibraryKnown;

	private ClusterAttribute _clusterAttribute;

	private bool _isClusterKnown;

	private QualifiedName _name;

	private static Dictionary<Type, IDataType> _typeMapping;

	public static readonly IDataType Void;

	public static readonly IDataType Boolean;

	public static readonly IDataType Byte;

	public static readonly IDataType SByte;

	public static readonly IDataType Int16;

	public static readonly IDataType UInt16;

	public static readonly IDataType Int32;

	public static readonly IDataType UInt32;

	public static readonly IDataType Int64;

	public static readonly IDataType UInt64;

	public static readonly IDataType Single;

	public static readonly IDataType Double;

	public static readonly IDataType String;

	public static readonly IDataType Object;

	public static readonly IDataType ComplexSingle;

	public static readonly IDataType ComplexDouble;

	public static readonly IDataType BooleanArray1D;

	public static readonly IDataType ByteArray1D;

	public static readonly IDataType SByteArray1D;

	public static readonly IDataType Int16Array1D;

	public static readonly IDataType UInt16Array1D;

	public static readonly IDataType Int32Array1D;

	public static readonly IDataType UInt32Array1D;

	public static readonly IDataType Int64Array1D;

	public static readonly IDataType UInt64Array1D;

	public static readonly IDataType SingleArray1D;

	public static readonly IDataType DoubleArray1D;

	public static readonly IDataType StringArray1D;

	public static readonly IDataType BooleanArray2D;

	public static readonly IDataType ByteArray2D;

	public static readonly IDataType SByteArray2D;

	public static readonly IDataType Int16Array2D;

	public static readonly IDataType UInt16Array2D;

	public static readonly IDataType Int32Array2D;

	public static readonly IDataType UInt32Array2D;

	public static readonly IDataType Int64Array2D;

	public static readonly IDataType UInt64Array2D;

	public static readonly IDataType SingleArray2D;

	public static readonly IDataType DoubleArray2D;

	public static readonly IDataType StringArray2D;

	public string AssemblyFullName => _type.Assembly.FullName;

	public TypeAttributes Attributes => _type.Attributes;

	public IDataType BaseType => FromType(_type.BaseType);

	public IDataType DeclaringType => FromType(_type.DeclaringType);

	public string FullName => _type.FullName;

	public GenericParameterAttributes GenericParameterAttributes => _type.GenericParameterAttributes;

	public int GenericParameterPosition => _type.GenericParameterPosition;

	public Guid GUID => _type.GUID;

	public bool HasElementType => _type.HasElementType;

	public bool IsAbstract => _type.IsAbstract;

	public bool IsAnsiClass => _type.IsAnsiClass;

	public bool IsArray => _type.IsArray;

	public bool IsAutoClass => _type.IsAutoClass;

	public bool IsAutoLayout => _type.IsAutoLayout;

	public bool IsByRef => _type.IsByRef;

	public bool IsClass => _type.IsClass;

	public bool IsCluster => ClusterAttribute != null;

	public bool IsCOMObject => _type.IsCOMObject;

	public bool IsCompiled => true;

	public bool IsContextful => false;

	public bool IsEnum => _type.IsEnum;

	public bool IsExplicitLayout => false;

	public bool IsGenericParameter => _type.IsGenericParameter;

	public bool IsGenericType => _type.IsGenericType;

	public bool IsGenericTypeDefinition => _type.IsGenericTypeDefinition;

	public bool IsImport => _type.IsImport;

	public bool IsInterface => _type.IsInterface;

	public bool IsLayoutSequential => false;

	public bool IsLibrary => LibraryAttribute != null;

	public bool IsMarshalByRef => false;

	public bool IsNestedAssembly => _type.IsNestedAssembly;

	public bool IsNestedFamANDAssem => _type.IsNestedFamANDAssem;

	public bool IsNestedFamily => _type.IsNestedFamily;

	public bool IsNestedFamORAssem => _type.IsNestedFamORAssem;

	public bool IsNestedPrivate => _type.IsNestedPrivate;

	public bool IsNestedPublic => _type.IsNestedPublic;

	public bool IsNotPublic => _type.IsNotPublic;

	public bool IsPointer => _type.IsPointer;

	public bool IsPrimitive => _type.IsPrimitive;

	public bool IsPublic => _type.IsPublic;

	public bool IsSealed => _type.IsSealed;

	public bool IsSerializable => false;

	public bool IsSpecialName => _type.IsSpecialName;

	public bool IsTypeDefinition => false;

	public bool IsUnicodeClass => _type.IsUnicodeClass;

	public bool IsValueType => _type.IsValueType;

	public Type CompiledType => _type;

	public MemberTypes MemberType => _type.MemberType;

	public string MemberName
	{
		get
		{
			if (IsCluster)
			{
				return ClusterName.ToString();
			}
			if (IsLibrary)
			{
				return LibraryName.ToString();
			}
			return _type.Name;
		}
	}

	public string Namespace => _type.Namespace;

	public IDataType ReflectedType => FromType(_type.ReflectedType);

	public TypeCode TypeCode => Type.GetTypeCode(_type);

	public IDataType TypeDefinitionDataType => null;

	public IConstructorInfo TypeInitializer => null;

	public QualifiedName Name
	{
		get
		{
			return _name;
		}
		set
		{
			throw new InvalidOperationException("Cannot change the named of a compiled type");
		}
	}

	public IQualifiedScope ParentScope
	{
		get
		{
			if (ReflectedType != null)
			{
				return (IQualifiedScope)FromType(_type.ReflectedType);
			}
			return null;
		}
	}

	public bool Partial
	{
		get
		{
			return false;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public IEnumerable<IQualifiedScope> ChildScopes => this.GetNestedTypes().OfType<IQualifiedScope>();

	public IEnumerable<IQualifiedObject> QualifiedObjects => this.GetMembers().OfType<IQualifiedObject>();

	public IEnumerable<IQualifiedDependency> QualifiedDependencies => Enumerable.Empty<IQualifiedDependency>();

	private QualifiedName LibraryName
	{
		get
		{
			if (LibraryAttribute != null)
			{
				return QualifiedName.Parse(LibraryAttribute.Name);
			}
			return null;
		}
	}

	private QualifiedName ClusterName
	{
		get
		{
			if (ClusterAttribute != null)
			{
				return QualifiedName.Parse(ClusterAttribute.Name);
			}
			return null;
		}
	}

	private ClusterAttribute ClusterAttribute
	{
		get
		{
			if (!_isClusterKnown)
			{
				_clusterAttribute = Attribute.GetCustomAttribute(_type, typeof(ClusterAttribute), inherit: true) as ClusterAttribute;
				_isClusterKnown = true;
			}
			return _clusterAttribute;
		}
	}

	private LibraryAttribute LibraryAttribute
	{
		get
		{
			if (!_isLibraryKnown)
			{
				_libraryAttribute = Attribute.GetCustomAttribute(_type, typeof(LibraryAttribute), inherit: true) as LibraryAttribute;
				_isLibraryKnown = true;
			}
			return _libraryAttribute;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static BuiltinDataType()
	{
		Void = new BuiltinDataType(typeof(void));
		Boolean = new BuiltinDataType(typeof(bool));
		Byte = new BuiltinDataType(typeof(byte));
		SByte = new BuiltinDataType(typeof(sbyte));
		Int16 = new BuiltinDataType(typeof(short));
		UInt16 = new BuiltinDataType(typeof(ushort));
		Int32 = new BuiltinDataType(typeof(int));
		UInt32 = new BuiltinDataType(typeof(uint));
		Int64 = new BuiltinDataType(typeof(long));
		UInt64 = new BuiltinDataType(typeof(ulong));
		Single = new BuiltinDataType(typeof(float));
		Double = new BuiltinDataType(typeof(double));
		String = new BuiltinDataType(typeof(string));
		Object = new BuiltinDataType(typeof(object));
		ComplexSingle = new BuiltinDataType(typeof(ComplexSingle));
		ComplexDouble = new BuiltinDataType(typeof(ComplexDouble));
		BooleanArray1D = new BuiltinDataType(typeof(bool[]));
		ByteArray1D = new BuiltinDataType(typeof(byte[]));
		SByteArray1D = new BuiltinDataType(typeof(sbyte[]));
		Int16Array1D = new BuiltinDataType(typeof(short[]));
		UInt16Array1D = new BuiltinDataType(typeof(ushort[]));
		Int32Array1D = new BuiltinDataType(typeof(int[]));
		UInt32Array1D = new BuiltinDataType(typeof(uint[]));
		Int64Array1D = new BuiltinDataType(typeof(long[]));
		UInt64Array1D = new BuiltinDataType(typeof(ulong[]));
		SingleArray1D = new BuiltinDataType(typeof(float[]));
		DoubleArray1D = new BuiltinDataType(typeof(double[]));
		StringArray1D = new BuiltinDataType(typeof(string[]));
		BooleanArray2D = new BuiltinDataType(typeof(bool[,]));
		ByteArray2D = new BuiltinDataType(typeof(byte[,]));
		SByteArray2D = new BuiltinDataType(typeof(sbyte[,]));
		Int16Array2D = new BuiltinDataType(typeof(short[,]));
		UInt16Array2D = new BuiltinDataType(typeof(ushort[,]));
		Int32Array2D = new BuiltinDataType(typeof(int[,]));
		UInt32Array2D = new BuiltinDataType(typeof(uint[,]));
		Int64Array2D = new BuiltinDataType(typeof(long[,]));
		UInt64Array2D = new BuiltinDataType(typeof(ulong[,]));
		SingleArray2D = new BuiltinDataType(typeof(float[,]));
		DoubleArray2D = new BuiltinDataType(typeof(double[,]));
		StringArray2D = new BuiltinDataType(typeof(string[,]));
		_typeMapping = new Dictionary<Type, IDataType>();
		_typeMapping[typeof(void)] = Void;
		_typeMapping[typeof(bool)] = Boolean;
		_typeMapping[typeof(byte)] = Byte;
		_typeMapping[typeof(sbyte)] = SByte;
		_typeMapping[typeof(short)] = Int16;
		_typeMapping[typeof(ushort)] = UInt16;
		_typeMapping[typeof(int)] = Int32;
		_typeMapping[typeof(uint)] = UInt32;
		_typeMapping[typeof(long)] = Int64;
		_typeMapping[typeof(ulong)] = UInt64;
		_typeMapping[typeof(float)] = Single;
		_typeMapping[typeof(double)] = Double;
		_typeMapping[typeof(string)] = String;
		_typeMapping[typeof(object)] = Object;
		_typeMapping[typeof(ComplexSingle)] = ComplexSingle;
		_typeMapping[typeof(ComplexDouble)] = ComplexDouble;
		_typeMapping[typeof(bool[])] = BooleanArray1D;
		_typeMapping[typeof(byte[])] = ByteArray1D;
		_typeMapping[typeof(sbyte[])] = SByteArray1D;
		_typeMapping[typeof(short[])] = Int16Array1D;
		_typeMapping[typeof(ushort[])] = UInt16Array1D;
		_typeMapping[typeof(int[])] = Int32Array1D;
		_typeMapping[typeof(uint[])] = UInt32Array1D;
		_typeMapping[typeof(long[])] = Int64Array1D;
		_typeMapping[typeof(ulong[])] = UInt64Array1D;
		_typeMapping[typeof(float[])] = SingleArray1D;
		_typeMapping[typeof(double[])] = DoubleArray1D;
		_typeMapping[typeof(string[])] = StringArray1D;
		_typeMapping[typeof(bool[,])] = BooleanArray2D;
		_typeMapping[typeof(byte[,])] = ByteArray2D;
		_typeMapping[typeof(sbyte[,])] = SByteArray2D;
		_typeMapping[typeof(short[,])] = Int16Array2D;
		_typeMapping[typeof(ushort[,])] = UInt16Array2D;
		_typeMapping[typeof(int[,])] = Int32Array2D;
		_typeMapping[typeof(uint[,])] = UInt32Array2D;
		_typeMapping[typeof(long[,])] = Int64Array2D;
		_typeMapping[typeof(ulong[,])] = UInt64Array2D;
		_typeMapping[typeof(float[,])] = SingleArray2D;
		_typeMapping[typeof(double[,])] = DoubleArray2D;
		_typeMapping[typeof(string[,])] = StringArray2D;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static IMemberInfo WrapMember(MemberInfo memberInfo)
	{
		if (memberInfo is ConstructorInfo)
		{
			return BuiltinConstructorInfo.FromConstructorInfo((ConstructorInfo)memberInfo);
		}
		if (memberInfo is PropertyInfo)
		{
			return BuiltinPropertyInfo.FromPropertyInfo((PropertyInfo)memberInfo);
		}
		if (memberInfo is Type)
		{
			return FromType((Type)memberInfo);
		}
		if (memberInfo is EventInfo)
		{
			return BuiltinEventInfo.FromEventInfo((EventInfo)memberInfo);
		}
		if (memberInfo is MethodInfo)
		{
			return BuiltinMethodInfo.FromMethodInfo((MethodInfo)memberInfo);
		}
		if (memberInfo is FieldInfo)
		{
			return BuiltinFieldInfo.FromFieldInfo((FieldInfo)memberInfo);
		}
		throw new InvalidOperationException("unknown member type");
	}

	public static IMemberInfo[] WrapMembers(MemberInfo[] memberInfo)
	{
		IMemberInfo[] array = new IMemberInfo[memberInfo.Length];
		for (int i = 0; i < memberInfo.Length; i++)
		{
			array[i] = WrapMember(memberInfo[i]);
		}
		return array;
	}

	public static Type[] ToTypes(IDataType[] dataTypes)
	{
		if (dataTypes != null)
		{
			for (int i = 0; i < dataTypes.Length; i++)
			{
				if (!(dataTypes[i] is BuiltinDataType))
				{
					throw new ArgumentException("Must all be implementations of RuntimeDataType", "dataTypes");
				}
			}
			Type[] array = new Type[dataTypes.Length];
			for (int j = 0; j < dataTypes.Length; j++)
			{
				array[j] = dataTypes[j].CompiledType;
			}
			return array;
		}
		return null;
	}

	public static Type ToType(IDataType dataType)
	{
		if (dataType == null)
		{
			return null;
		}
		if (!dataType.IsCompiled)
		{
			throw new ArgumentException("cannot convert data type to type", "dataType");
		}
		return dataType.CompiledType;
	}

	public static IDataType[] FromTypes(Type[] types)
	{
		IDataType[] array = new IDataType[types.Length];
		for (int i = 0; i < types.Length; i++)
		{
			array[i] = FromType(types[i]);
		}
		return array;
	}

	public static IDataType FromType(Type type)
	{
		if ((object)type == null)
		{
			return null;
		}
		if (_typeMapping.TryGetValue(type, out var value))
		{
			return value;
		}
		value = new BuiltinDataType(type);
		_typeMapping[type] = value;
		return value;
	}

	public static bool TryParse(string text, out IDataType dataType)
	{
		if (text == null)
		{
			dataType = null;
			return false;
		}
		using StringReader reader = new StringReader(text);
		return TryParse(reader, out dataType);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public static bool TryParse(TextReader reader, out IDataType dataType)
	{
		dataType = null;
		if (reader == null)
		{
			return false;
		}
		int num = reader.Peek();
		if (char.IsWhiteSpace((char)num))
		{
			reader.Read();
			num = reader.Peek();
		}
		switch (num)
		{
		case 91:
		{
			reader.Read();
			int result = 1;
			StringBuilder stringBuilder2 = new StringBuilder();
			num = reader.Read();
			num = EatWhiteSpace(reader, num);
			while (char.IsDigit((char)num))
			{
				stringBuilder2.Append((char)num);
				num = reader.Read();
			}
			if (stringBuilder2.Length == 0)
			{
				throw new ArgumentException("Invalid array rank", "reader");
			}
			if (!int.TryParse(stringBuilder2.ToString(), out result))
			{
				throw new ArgumentException("Invalid array rank", "reader");
			}
			num = EatWhiteSpace(reader, num);
			if ((ushort)num != 44)
			{
				throw new ArgumentException("Invalid array", "reader");
			}
			num = EatWhiteSpace(reader, num);
			bool flag = TryParse(reader, out var dataType2);
			num = reader.Read();
			if (num != 93)
			{
				throw new ArgumentException("Invalid array", "reader");
			}
			if (flag)
			{
				if (result == 1)
				{
					dataType = dataType2.MakeArrayDataType();
					return true;
				}
				dataType = dataType2.MakeArrayDataType(result);
				return true;
			}
			return false;
		}
		case 123:
			return false;
		case 40:
			return false;
		default:
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (num != 123 && num != 125 && num != 40 && num != 41 && num != 91 && num != 93 && num != 44 && num != -1)
			{
				num = reader.Read();
				if (num == 92)
				{
					num = reader.Read();
					num = reader.Read();
					stringBuilder.Append((char)num);
				}
				stringBuilder.Append((char)num);
				num = reader.Peek();
			}
			switch (stringBuilder.ToString().Trim())
			{
			case "Void":
				dataType = Void;
				return true;
			case "Byte":
				dataType = Byte;
				return true;
			case "Boolean":
				dataType = Boolean;
				return true;
			case "SByte":
				dataType = SByte;
				return true;
			case "Int16":
				dataType = Int16;
				return true;
			case "UInt16":
				dataType = UInt16;
				return true;
			case "Int32":
				dataType = Int32;
				return true;
			case "UInt32":
				dataType = UInt32;
				return true;
			case "Int64":
				dataType = Int64;
				return true;
			case "UInt64":
				dataType = UInt64;
				return true;
			case "Single":
				dataType = Single;
				return true;
			case "Double":
				dataType = Double;
				return true;
			case "String":
				dataType = String;
				return true;
			case "Object":
				dataType = Object;
				return true;
			default:
				return false;
			}
		}
		}
	}

	private static int EatWhiteSpace(TextReader reader, int c)
	{
		while (char.IsWhiteSpace((char)c))
		{
			c = reader.Read();
		}
		return c;
	}

	protected BuiltinDataType(Type type)
	{
		_type = type;
		_name = GetQualifiedName();
	}

	public bool Equals(IDataType o)
	{
		return _type.Equals(o.CompiledType);
	}

	public virtual int GetArrayRank()
	{
		return _type.GetArrayRank();
	}

	public IConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, IDataType[] types, ParameterModifier[] modifiers)
	{
		return BuiltinConstructorInfo.FromConstructorInfo(_type.GetConstructor(bindingAttr, binder, ToTypes(types), modifiers));
	}

	public IConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
	{
		ConstructorInfo[] constructors = _type.GetConstructors(bindingAttr);
		IConstructorInfo[] array = new BuiltinConstructorInfo[constructors.Length];
		for (int i = 0; i < constructors.Length; i++)
		{
			array[i] = BuiltinConstructorInfo.FromConstructorInfo(constructors[i]);
		}
		return array;
	}

	public object[] GetCustomAttributes(bool inherit)
	{
		return _type.GetCustomAttributes(inherit);
	}

	public object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return _type.GetCustomAttributes(attributeType, inherit);
	}

	public IMemberInfo[] GetDefaultMembers()
	{
		MemberInfo[] defaultMembers = _type.GetDefaultMembers();
		IMemberInfo[] array = new IMemberInfo[defaultMembers.Length];
		for (int i = 0; i < defaultMembers.Length; i++)
		{
			array[i] = WrapMember(defaultMembers[i]);
		}
		return array;
	}

	public IDataType GetElementType()
	{
		Type elementType = _type.GetElementType();
		if ((object)elementType != null)
		{
			return FromType(elementType);
		}
		return null;
	}

	public IEventInfo GetEvent(string name, BindingFlags bindingAttr)
	{
		EventInfo eventInfo = _type.GetEvent(name, bindingAttr);
		if ((object)eventInfo != null)
		{
			return BuiltinEventInfo.FromEventInfo(eventInfo);
		}
		return null;
	}

	public IEventInfo[] GetEvents(BindingFlags bindingAttr)
	{
		EventInfo[] events = _type.GetEvents(bindingAttr);
		IEventInfo[] array = new IEventInfo[events.Length];
		for (int i = 0; i < events.Length; i++)
		{
			array[i] = BuiltinEventInfo.FromEventInfo(events[i]);
		}
		return array;
	}

	public IFieldInfo GetField(string name, BindingFlags bindingAttr)
	{
		return BuiltinFieldInfo.FromFieldInfo(_type.GetField(name, bindingAttr));
	}

	public IFieldInfo[] GetFields(BindingFlags bindingAttr)
	{
		FieldInfo[] fields = _type.GetFields(bindingAttr);
		IFieldInfo[] array = new IFieldInfo[fields.Length];
		for (int i = 0; i < fields.Length; i++)
		{
			array[i] = BuiltinFieldInfo.FromFieldInfo(fields[i]);
		}
		return array;
	}

	public IDataType[] GetGenericArguments()
	{
		return FromTypes(_type.GetGenericArguments());
	}

	public IDataType[] GetGenericParameterConstraints()
	{
		return FromTypes(_type.GetGenericParameterConstraints());
	}

	public IDataType GetGenericTypeDefinition()
	{
		return FromType(_type.GetGenericTypeDefinition());
	}

	public IDataType GetInterface(string name, bool ignoreCase)
	{
		Type type = _type.GetInterface(name, ignoreCase);
		if ((object)type != null)
		{
			return FromType(type);
		}
		return null;
	}

	public InterfaceMapping GetInterfaceMap(IDataType interfaceType)
	{
		return _type.GetInterfaceMap(((BuiltinDataType)interfaceType)._type);
	}

	public IDataType[] GetInterfaces()
	{
		return FromTypes(_type.GetInterfaces());
	}

	public IMemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
	{
		return WrapMembers(_type.GetMember(name, type, bindingAttr));
	}

	public IMemberInfo[] GetMembers(BindingFlags bindingAttr)
	{
		return WrapMembers(_type.GetMembers(bindingAttr));
	}

	public IMethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, IDataType[] types, ParameterModifier[] modifiers)
	{
		return BuiltinMethodInfo.FromMethodInfo(_type.GetMethod(name, bindingAttr, binder, callConvention, ToTypes(types), modifiers));
	}

	public IMethodInfo[] GetMethods(BindingFlags bindingAttr)
	{
		MethodInfo[] methods = _type.GetMethods(bindingAttr);
		IMethodInfo[] array = new IMethodInfo[methods.Length];
		for (int i = 0; i < methods.Length; i++)
		{
			array[i] = BuiltinMethodInfo.FromMethodInfo(methods[i]);
		}
		return array;
	}

	public IDataType GetNestedType(string name, BindingFlags bindingAttr)
	{
		return FromType(_type.GetNestedType(name, bindingAttr));
	}

	public IDataType[] GetNestedTypes(BindingFlags bindingAttr)
	{
		return FromTypes(_type.GetNestedTypes(bindingAttr));
	}

	public IPropertyInfo[] GetProperties(BindingFlags bindingAttr)
	{
		PropertyInfo[] properties = _type.GetProperties(bindingAttr);
		IPropertyInfo[] array = new IPropertyInfo[properties.Length];
		for (int i = 0; i < properties.Length; i++)
		{
			array[i] = BuiltinPropertyInfo.FromPropertyInfo(properties[i]);
		}
		return array;
	}

	public IPropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, IDataType returnType, IDataType[] types, ParameterModifier[] modifiers)
	{
		return BuiltinPropertyInfo.FromPropertyInfo(_type.GetProperty(name, bindingAttr, binder, ToType(returnType), ToTypes(types), modifiers));
	}

	public bool IsAssignableFrom(IDataType c)
	{
		if (IsArray && c.IsArray)
		{
			if (GetArrayRank() == c.GetArrayRank())
			{
				return GetElementType().IsAssignableFrom(c.GetElementType());
			}
			return false;
		}
		return _type.IsAssignableFrom(((BuiltinDataType)c)._type);
	}

	public bool IsDefined(Type attributeType, bool inherit)
	{
		return _type.IsDefined(attributeType, inherit);
	}

	public bool IsInstanceOfType(object o)
	{
		return _type.IsInstanceOfType(o);
	}

	public bool IsSubclassOf(IDataType c)
	{
		return _type.IsSubclassOf(((BuiltinDataType)c)._type);
	}

	public IDataType MakeArrayDataType()
	{
		return FromType(_type.MakeArrayType());
	}

	public IDataType MakeArrayDataType(int rank)
	{
		if (rank == 1)
		{
			return FromType(_type.MakeArrayType());
		}
		return FromType(_type.MakeArrayType(rank));
	}

	public IDataType MakeByRefDataType()
	{
		return FromType(_type.MakeByRefType());
	}

	public IDataType MakePointerDataType()
	{
		return FromType(_type.MakePointerType());
	}

	public object CreateDefaultValue()
	{
		if (this == Void)
		{
			return null;
		}
		if (_type.IsArray)
		{
			int[] lengths = new int[_type.GetArrayRank()];
			return Array.CreateInstance(_type.GetElementType(), lengths);
		}
		if ((object)_type == typeof(string))
		{
			return string.Empty;
		}
		if (_type.IsValueType)
		{
			return Activator.CreateInstance(_type);
		}
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public IEnumerable<IQualifiedObject> Resolve(QualifiedName scopeName, QualifiedName qualifiedName)
	{
		foreach (IQualifiedObject m in this.GetMembers().OfType<IQualifiedObject>())
		{
			if (qualifiedName.IsLeaf && qualifiedName.Equals(m.Name))
			{
				yield return m;
			}
			if (!qualifiedName.IsBranch || !qualifiedName.TryTrim(m.Name, out var remainingName) || !(m is IQualifiedScope nestedScope))
			{
				continue;
			}
			IEnumerable<IQualifiedObject> nestedResults = nestedScope.Resolve(remainingName);
			foreach (IQualifiedObject item in nestedResults)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<IQualifiedDependency> GetDependencySources(IQualifiedObject target)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<IQualifiedObject> GetDependencyTargets(IQualifiedDependency source)
	{
		throw new NotImplementedException();
	}

	public string GetUniqueName(string baseName, Func<string, string> transform, StringComparison comparison)
	{
		throw new NotImplementedException();
	}

	public override string ToString()
	{
		if (this == Void)
		{
			return "Void";
		}
		switch (TypeCode)
		{
		case TypeCode.Boolean:
			return "Boolean";
		case TypeCode.Byte:
			return "Byte";
		case TypeCode.Char:
			return "Char";
		case TypeCode.DBNull:
			return "DBNull";
		case TypeCode.DateTime:
			return "DateTime";
		case TypeCode.Decimal:
			return "Decimal";
		case TypeCode.Double:
			return "Double";
		case TypeCode.Empty:
			return "Void";
		case TypeCode.Int16:
			return "Int16";
		case TypeCode.Int32:
			return "Int32";
		case TypeCode.Int64:
			return "Int64";
		case TypeCode.Object:
			if (IsArray)
			{
				return GetElementType().ToString() + "[" + new string(',', GetArrayRank() - 1) + "]";
			}
			if (IsGenericType)
			{
				return string.Empty;
			}
			if (IsGenericTypeDefinition)
			{
				return string.Empty;
			}
			if (IsEnum)
			{
				return string.Empty;
			}
			return Name.ToString();
		case TypeCode.SByte:
			return "SByte";
		case TypeCode.Single:
			return "Single";
		case TypeCode.String:
			return "String";
		case TypeCode.UInt16:
			return "UInt16";
		case TypeCode.UInt32:
			return "UInt32";
		case TypeCode.UInt64:
			return "UInt64";
		default:
			return "void";
		}
	}

	private QualifiedName GetQualifiedName()
	{
		if (IsLibrary)
		{
			return LibraryName;
		}
		if (IsCluster)
		{
			return ClusterName;
		}
		if (ReflectedType != null || DeclaringType != null)
		{
			return new QualifiedName(_type.Name);
		}
		return new QualifiedName(_type.FullName.Split(new char[1] { '.' }));
	}
}

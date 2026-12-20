using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public abstract class EnumObject : IComparable
{
	private sealed class EnumObjectMemberContainer
	{
		private const BindingFlags MemberBindingFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;

		private readonly Type _type;

		private readonly int _parameterlessMemberCount;

		private readonly ReadOnlyCollection<EnumObjectMember> _members;

		public EnumObjectMemberContainer(Type type)
		{
			Log.Info("EnumObject", "Searching for {0} members on type {1}.", typeof(EnumObject), type);
			_type = type;
			List<ParameterlessMember> list = new List<ParameterlessMember>();
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			foreach (PropertyInfo propertyInfo in properties)
			{
				Log.Verbose("EnumObject", "Testing property '{0}' on {1} type {2}.", propertyInfo, typeof(EnumObject), type);
				ParameterlessMember parameterlessMember = new ParameterlessMember(propertyInfo);
				if (IsEnumObjectMember(type, parameterlessMember))
				{
					Log.Verbose("EnumObject", "Found property member {0} on {1} type {2}.", parameterlessMember.Name, typeof(EnumObject), type);
					list.Add(parameterlessMember);
				}
			}
			FieldInfo[] fields = type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			foreach (FieldInfo fieldInfo in fields)
			{
				Log.Verbose("EnumObject", "Testing field '{0}' on {1} type {2}.", fieldInfo, typeof(EnumObject), type);
				ParameterlessMember parameterlessMember2 = new ParameterlessMember(fieldInfo);
				if (IsEnumObjectMember(type, parameterlessMember2))
				{
					Log.Verbose("EnumObject", "Found field member {0} on {1} type {2}.", parameterlessMember2.Name, typeof(EnumObject), type);
					list.Add(parameterlessMember2);
				}
			}
			list.Sort();
			_parameterlessMemberCount = list.Count;
			Log.Info("EnumObject", "Found {0} parameterless {1} members on type {2}.", _parameterlessMemberCount, typeof(EnumObject), type);
			List<ParameterizedMember> list2 = new List<ParameterizedMember>();
			MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			foreach (MethodInfo methodInfo in methods)
			{
				Log.Verbose("EnumObject", "Testing method '{0}' on {1} type {2}.", methodInfo, typeof(EnumObject), type);
				if (!methodInfo.IsSpecialName && (object)methodInfo.DeclaringType != typeof(EnumObject))
				{
					ParameterizedMember parameterizedMember = new ParameterizedMember(methodInfo);
					if (IsEnumObjectMember(type, parameterizedMember))
					{
						Log.Verbose("EnumObject", "Found method member {0} on {1} type {2}.", parameterizedMember.Name, typeof(EnumObject), type);
						list2.Add(parameterizedMember);
					}
				}
			}
			list2.Sort();
			Log.Info("EnumObject", "Found {0} parameterized {1} members on type {2}.", list2.Count, typeof(EnumObject), type);
			int num = _parameterlessMemberCount + list2.Count;
			EnumObjectMember[] array = new EnumObjectMember[num];
			for (int l = 0; l < num; l++)
			{
				EnumObjectMember enumObjectMember;
				if (l < _parameterlessMemberCount)
				{
					enumObjectMember = list[l];
				}
				else
				{
					int index = l - _parameterlessMemberCount;
					enumObjectMember = list2[index];
				}
				array[l] = enumObjectMember;
			}
			_members = new ReadOnlyCollection<EnumObjectMember>(array);
		}

		public EnumObject[] GetParameterlessValues()
		{
			EnumObject[] array = new EnumObject[_parameterlessMemberCount];
			for (int i = 0; i < array.Length; i++)
			{
				ParameterlessMember parameterlessMember = (ParameterlessMember)_members[i];
				EnumObject value = parameterlessMember.GetValue();
				array[i] = value;
			}
			return array;
		}

		public EnumObject Parse(string value, bool ignoreCase)
		{
			string input = ConversionUtility.RemoveWhitespace(value);
			string[] arguments = (ConversionUtility.Separate(input, ":", out var name, out var afterSeparator) ? afterSeparator.Split(new char[1] { ',' }) : null);
			StringComparison stringComparison = (ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
			EnumObjectMember[] array = ConversionUtility.ToArray(_members);
			Array.Sort(array, (EnumObjectMember x, EnumObjectMember y) =>
			{
				if (object.ReferenceEquals(x, y))
				{
					return 0;
				}
				int num2 = x.Name.IndexOf(name, stringComparison);
				int num3 = y.Name.IndexOf(name, stringComparison);
				return (num2 == num3) ? x.Parameters.Count.CompareTo(y.Parameters.Count) : num3.CompareTo(num2);
			});
			EnumObject result = null;
			EnumObjectMember[] array2 = array;
			foreach (EnumObjectMember enumObjectMember in array2)
			{
				EnumObject value2 = enumObjectMember.GetValue(arguments);
				if (value2 != null && string.Compare(name, value2.Name, stringComparison) == 0)
				{
					result = value2;
					break;
				}
			}
			return result;
		}

		private static bool IsEnumObjectMember(Type underlyingType, ParameterlessMember member)
		{
			EnumObject value = member.GetValue();
			return IsEnumObjectValue(underlyingType, value);
		}

		private static bool IsEnumObjectMember(Type underlyingType, ParameterizedMember member)
		{
			return IsEnumObjectType(underlyingType, member.DeclaredType);
		}

		private static bool IsEnumObjectValue(Type underlyingType, EnumObject value)
		{
			return value != null && IsEnumObjectType(underlyingType, value.UnderlyingType);
		}

		private static bool IsEnumObjectType(Type underlyingType, Type valueUnderlyingType)
		{
			return valueUnderlyingType?.IsAssignableFrom(underlyingType) ?? false;
		}
	}

	private abstract class EnumObjectMember : IComparable<EnumObjectMember>, IComparable
	{
		private static readonly ReadOnlyCollection<ParameterInfo> EmptyParameters = new ReadOnlyCollection<ParameterInfo>(new ParameterInfo[0]);

		public readonly string Name;

		public readonly Type DeclaredType;

		public readonly ReadOnlyCollection<ParameterInfo> Parameters;

		private readonly string _toString;

		protected EnumObjectMember(string name, Type declaredType, IList<ParameterInfo> parameters)
		{
			Name = name;
			DeclaredType = declaredType;
			_toString = DeclaredType.Name + " " + Name;
			if (parameters == null)
			{
				Parameters = EmptyParameters;
				return;
			}
			Parameters = new ReadOnlyCollection<ParameterInfo>(parameters);
			string[] array = new string[Parameters.Count];
			for (int i = 0; i < array.Length; i++)
			{
				ParameterInfo parameterInfo = Parameters[i];
				array[i] = parameterInfo.ParameterType.Name + " " + parameterInfo.Name;
			}
			_toString = _toString + "(" + string.Join(", ", array) + ")";
		}

		public abstract EnumObject GetValue(string[] arguments);

		public sealed override string ToString()
		{
			return _toString;
		}

		public int CompareTo(EnumObjectMember other)
		{
			if (other != null)
			{
				return Name.CompareTo(other.Name);
			}
			return 1;
		}

		int IComparable.CompareTo(object obj)
		{
			return CompareTo(obj as EnumObjectMember);
		}
	}

	private sealed class ParameterlessMember : EnumObjectMember
	{
		private readonly Func<object> _getRawValue;

		public ParameterlessMember(PropertyInfo property)
			: base(property.Name, property.PropertyType, null)
		{
			Func<object> getRawValue = () => property.GetValue(null, null);
			_getRawValue = getRawValue;
		}

		public ParameterlessMember(FieldInfo field)
			: base(field.Name, field.FieldType, null)
		{
			Func<object> getRawValue = () => field.GetValue(null);
			_getRawValue = getRawValue;
		}

		public EnumObject GetValue()
		{
			return GetValue(null);
		}

		public override EnumObject GetValue(string[] arguments)
		{
			object obj = ((arguments == null || arguments.Length == 0) ? _getRawValue() : null);
			return obj as EnumObject;
		}
	}

	private sealed class ParameterizedMember : EnumObjectMember
	{
		private readonly MethodInfo _method;

		public ParameterizedMember(MethodInfo method)
			: base(method.Name, method.ReturnType, method.GetParameters())
		{
			_method = method;
		}

		public override EnumObject GetValue(string[] arguments)
		{
			if (arguments == null)
			{
				arguments = new string[0];
			}
			bool flag = arguments.Length <= Parameters.Count + 1;
			object[] array = new object[Parameters.Count];
			Queue<string> queue = new Queue<string>();
			int num = 0;
			while (flag && num < arguments.Length)
			{
				string text = arguments[num];
				if (ConversionUtility.Separate(text, "=", out var beforeSeparator, out var afterSeparator))
				{
					ParameterInfo parameterInfo = FindParameterByName(beforeSeparator, Parameters);
					if (parameterInfo == null)
					{
						flag = false;
					}
					else
					{
						Type parameterType = parameterInfo.ParameterType;
						int num2 = Parameters.IndexOf(parameterInfo);
						flag = TryParseArgument(afterSeparator, parameterType, out array[num2]);
					}
				}
				else
				{
					queue.Enqueue(text);
				}
				num++;
			}
			int num3 = 0;
			while (flag && queue.Count > 0 && num3 < array.Length)
			{
				if (array[num3] == null)
				{
					string text2 = queue.Dequeue();
					ParameterInfo parameterInfo2 = Parameters[num3];
					Type parameterType2 = parameterInfo2.ParameterType;
					flag = TryParseArgument(text2, parameterType2, out array[num3]);
					if (!flag && (object)parameterType2 == typeof(bool) && string.Compare(parameterInfo2.Name, text2, StringComparison.OrdinalIgnoreCase) == 0)
					{
						array[num3] = true;
						flag = true;
					}
				}
				num3++;
			}
			bool flag2 = queue.Count == 0 || (queue.Count == 1 && string.IsNullOrEmpty(queue.Peek()));
			bool flag3 = flag && flag2 && Array.IndexOf(array, null) < 0;
			object obj = null;
			if (flag3)
			{
				try
				{
					obj = _method.Invoke(null, array);
				}
				catch (TargetInvocationException)
				{
				}
			}
			return obj as EnumObject;
		}

		private static ParameterInfo FindParameterByName(string name, IEnumerable<ParameterInfo> parameters)
		{
			foreach (ParameterInfo parameter in parameters)
			{
				if (string.Compare(name, parameter.Name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return parameter;
				}
			}
			return null;
		}

		private static bool TryParseArgument(string argument, Type type, out object parsedArgument)
		{
			bool result = false;
			parsedArgument = null;
			try
			{
				parsedArgument = ConversionUtility.ConvertToType(argument, type);
				result = true;
			}
			catch (FormatException)
			{
			}
			catch (InvalidCastException)
			{
			}
			return result;
		}
	}

	private const string LogCategory = "EnumObject";

	private static readonly LazyMap<Type, EnumObjectMemberContainer> EnumObjectMembers = new LazyMap<Type, EnumObjectMemberContainer>((Type type) => new EnumObjectMemberContainer(type));

	public abstract Type UnderlyingType { get; }

	public virtual string Name => (UnderlyingType ?? typeof(EnumObject)).Name;

	public override string ToString()
	{
		return Name;
	}

	public int CompareTo(object obj)
	{
		if (obj != null && !(obj is EnumObject))
		{
			throw ExceptionBuilder.ObjectMustBeEnumObject("obj");
		}
		EnumObject enumObject = (EnumObject)obj;
		int num = ((enumObject == null) ? 1 : (((object)UnderlyingType == enumObject.UnderlyingType) ? string.CompareOrdinal(Name, enumObject.Name) : string.CompareOrdinal(UnderlyingType.FullName, enumObject.UnderlyingType.FullName)));
		if (num == 0)
		{
			num = CompareParameters(enumObject);
		}
		return Math.Sign(num);
	}

	protected virtual int CompareParameters(EnumObject other)
	{
		return 0;
	}

	public static string[] GetNames(Type type)
	{
		CheckTypeParameter(type);
		EnumObject[] values = GetValues(type);
		string[] array = new string[values.Length];
		for (int i = 0; i < values.Length; i++)
		{
			array[i] = values[i].Name;
		}
		return array;
	}

	public static EnumObject[] GetValues(Type type)
	{
		CheckTypeParameter(type);
		EnumObjectMemberContainer enumObjectMemberContainer = EnumObjectMembers[type];
		return enumObjectMemberContainer.GetParameterlessValues();
	}

	public static EnumObject Parse(Type type, string value)
	{
		return Parse(type, value, ignoreCase: false);
	}

	public static EnumObject Parse(Type type, string value, bool ignoreCase)
	{
		CheckTypeParameter(type);
		EnumObjectMemberContainer enumObjectMemberContainer = EnumObjectMembers[type];
		EnumObject enumObject = enumObjectMemberContainer.Parse(value, ignoreCase);
		if (enumObject == null)
		{
			throw ExceptionBuilder.EnumObjectNotFound("value");
		}
		return enumObject;
	}

	private static void CheckTypeParameter(Type type)
	{
		if ((object)type == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("type");
		}
		if (!typeof(EnumObject).IsAssignableFrom(type))
		{
			throw ExceptionBuilder.TypeMustBeEnumObject("type");
		}
	}
}

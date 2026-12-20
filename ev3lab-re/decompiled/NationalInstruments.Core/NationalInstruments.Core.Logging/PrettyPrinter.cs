using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;

namespace NationalInstruments.Core.Logging;

public sealed class PrettyPrinter
{
	internal const string NullValue = "(null)";

	private const string ItemSeparator = ", ";

	private const string PropertyExceptionFormat = "<Property accessor threw {0}: {1}>";

	private const string ReflectionExceptionFormat = "<Reflection threw {0}: {1}>";

	private const string WriteOnlyProperty = "<Write-Only Property>";

	private const string BackLinkFormat = "<Back Link: {0}>";

	private const char CharacterQuotes = '\'';

	private const char StringQuotes = '"';

	private const char ObjectBegin = '{';

	private const char ObjectEnd = '}';

	private const char EnumerableBegin = '[';

	private const string EnumerableCountPrefix = "0..";

	private const char EnumerableEnd = ']';

	private const string MemberEquals = " = ";

	private const string ComplexTypeMetaDataSeparator = ": ";

	private const string Indent = "    ";

	private readonly Stack<object> _depth = new Stack<object>();

	private readonly bool _includePrivateMembers;

	private readonly int _maxDepth;

	private readonly bool _singleLine;

	private readonly StringBuilder _stringBuilder = new StringBuilder(1024);

	private PrettyPrinter(bool singleLine, int recursiveDepth, bool includePrivateMembers)
	{
		_singleLine = singleLine;
		_maxDepth = recursiveDepth;
		_includePrivateMembers = includePrivateMembers;
	}

	public static string PrettyPrint(object value, bool singleLine, int recursiveDepth, bool includePrivateMembers)
	{
		if (recursiveDepth < 0)
		{
			throw new ArgumentOutOfRangeException("recursiveDepth");
		}
		PrettyPrinter prettyPrinter = new PrettyPrinter(singleLine, recursiveDepth, includePrivateMembers);
		prettyPrinter.PrettyPrint(value);
		return prettyPrinter._stringBuilder.ToString();
	}

	private void PrettyPrint(object value)
	{
		if (_depth.Count >= _maxDepth || value == null || value is ValueType || value is string)
		{
			AppendLeafValue(value);
			return;
		}
		if (_depth.Contains(value))
		{
			_stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Back Link: {0}>", new object[1] { value });
			return;
		}
		_depth.Push(value);
		if (value is IEnumerable enumerable)
		{
			AppendEnumerable(enumerable);
		}
		else
		{
			AppendObject(value);
		}
		_depth.Pop();
	}

	private void AppendLeafValue(object value)
	{
		if (value == null)
		{
			_stringBuilder.Append("(null)");
		}
		else if (value is char)
		{
			_stringBuilder.Append('\'');
			_stringBuilder.Append((char)value);
			_stringBuilder.Append('\'');
		}
		else if (value is string value2)
		{
			_stringBuilder.Append('"');
			_stringBuilder.Append(value2);
			_stringBuilder.Append('"');
		}
		else if (value is ValueType)
		{
			_stringBuilder.Append(value.ToString());
		}
		else if (value is IEnumerable enumerable)
		{
			_stringBuilder.Append('[');
			AppendEnumerableCount(enumerable);
			_stringBuilder.Append(']');
		}
		else
		{
			_stringBuilder.Append('{');
			_stringBuilder.Append(value.ToString());
			_stringBuilder.Append('}');
		}
	}

	private bool AppendEnumerableCount(IEnumerable enumerable)
	{
		int num = ((enumerable is IList list) ? list.Count : enumerable.Cast<object>().Count());
		if (num > 0)
		{
			_stringBuilder.Append("0..");
			_stringBuilder.Append(num - 1);
			return true;
		}
		return false;
	}

	private void AppendEnumerable(IEnumerable enumerable)
	{
		_stringBuilder.Append('[');
		if (AppendEnumerableCount(enumerable))
		{
			_stringBuilder.Append(": ");
			bool flag = true;
			foreach (object item in enumerable)
			{
				if (!flag)
				{
					_stringBuilder.Append(", ");
				}
				flag = false;
				PrettyPrint(item);
			}
		}
		_stringBuilder.Append(']');
	}

	private void AppendObject(object obj)
	{
		Type type = obj.GetType();
		_stringBuilder.Append('{');
		_stringBuilder.Append(type.Name);
		_stringBuilder.Append(": ");
		BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
		if (_includePrivateMembers && (type.Namespace == null || !type.Namespace.StartsWith("System", StringComparison.Ordinal)))
		{
			bindingFlags |= BindingFlags.NonPublic;
		}
		bool flag = true;
		foreach (MemberInfo item in from member in type.GetMembers(bindingFlags)
			orderby member.Name
			select member)
		{
			if ((item.MemberType != MemberTypes.Property && item.MemberType != MemberTypes.Field && item.MemberType != MemberTypes.Event) || (item.MemberType == MemberTypes.Field && item.Name.EndsWith("k__BackingField", StringComparison.Ordinal)))
			{
				continue;
			}
			if (_singleLine)
			{
				if (!flag)
				{
					_stringBuilder.Append(", ");
				}
				flag = false;
			}
			else
			{
				_stringBuilder.AppendLine();
				for (int num = 0; num < _depth.Count; num++)
				{
					_stringBuilder.Append("    ");
				}
			}
			AppendMember(obj, item);
		}
		_stringBuilder.Append('}');
	}

	private void AppendMember(object obj, MemberInfo member)
	{
		_stringBuilder.Append(member.Name);
		_stringBuilder.Append(" = ");
		object value;
		try
		{
			if (member is FieldInfo fieldInfo)
			{
				value = fieldInfo.GetValue(obj);
			}
			else
			{
				PropertyInfo propertyInfo = (PropertyInfo)member;
				if (!propertyInfo.CanRead)
				{
					_stringBuilder.Append("<Write-Only Property>");
					return;
				}
				value = propertyInfo.GetValue(obj, null);
			}
		}
		catch (TargetInvocationException ex)
		{
			Exception innerException = ex.InnerException;
			_stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Property accessor threw {0}: {1}>", new object[2]
			{
				innerException.GetType().Name,
				innerException.Message
			});
			return;
		}
		catch (Exception ex2)
		{
			_stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Reflection threw {0}: {1}>", new object[2]
			{
				ex2.GetType().Name,
				ex2.Message
			});
			return;
		}
		PrettyPrint(value);
	}
}

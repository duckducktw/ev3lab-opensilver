using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class MarkupExtension
{
	private Dictionary<string, object> _properties;

	public string Name { get; set; }

	public Dictionary<string, object> Properties => _properties;

	public Dictionary<string, string> NamespacePrefixes { get; private set; }

	public MarkupExtension()
	{
		_properties = new Dictionary<string, object>();
		NamespacePrefixes = new Dictionary<string, string>();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || (object)GetType() != obj.GetType())
		{
			return false;
		}
		MarkupExtension markupExtension = (MarkupExtension)obj;
		if (!markupExtension.Name.Equals(Name))
		{
			return false;
		}
		if (markupExtension.Properties.Count != Properties.Count)
		{
			return false;
		}
		foreach (KeyValuePair<string, object> property in Properties)
		{
			if (markupExtension.Properties.TryGetValue(property.Key, out var value))
			{
				if ((object)property.Value.GetType() != value.GetType())
				{
					return false;
				}
				if (!property.Value.Equals(value))
				{
					return false;
				}
				continue;
			}
			return false;
		}
		if (markupExtension.NamespacePrefixes.Count != NamespacePrefixes.Count)
		{
			return false;
		}
		foreach (KeyValuePair<string, string> namespacePrefix in NamespacePrefixes)
		{
			if (markupExtension.NamespacePrefixes.TryGetValue(namespacePrefix.Key, out var value2))
			{
				if ((object)namespacePrefix.Value.GetType() != value2.GetType())
				{
					return false;
				}
				if (!namespacePrefix.Value.Equals(value2))
				{
					return false;
				}
				continue;
			}
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(MarkupExtension lhs, MarkupExtension rhs)
	{
		if (!object.ReferenceEquals(lhs, null))
		{
			return lhs.Equals(rhs);
		}
		return object.ReferenceEquals(rhs, null);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(MarkupExtension lhs, MarkupExtension rhs)
	{
		if (!object.ReferenceEquals(lhs, null))
		{
			return !lhs.Equals(rhs);
		}
		return !object.ReferenceEquals(rhs, null);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.Append(EscapeString(Name));
		bool flag = true;
		foreach (string key in Properties.Keys)
		{
			stringBuilder.Append(flag ? " " : ", ");
			stringBuilder.Append(EscapeString(key));
			object obj = Properties[key];
			if (obj is string && !string.IsNullOrEmpty(obj.ToString()))
			{
				stringBuilder.Append("=" + EscapeString(obj as string));
			}
			else if (obj is MarkupExtension)
			{
				stringBuilder.Append("=" + obj.ToString());
			}
			flag = false;
		}
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	public static MarkupExtension ParseMarkupExtension(string expression)
	{
		int index = 0;
		return ParseMarkupExtension(expression, ref index);
	}

	private static MarkupExtension ParseMarkupExtension(string str, ref int index)
	{
		MarkupExtension markupExtension = new MarkupExtension();
		ParseToken('{', str, ref index);
		markupExtension.Name = ParseIdentifier(str, ref index);
		while (str[index] != '}')
		{
			if (str[index] == ',')
			{
				ParseToken(',', str, ref index);
			}
			try
			{
				ParseAttribute(out var name, out var value, str, ref index);
				markupExtension._properties.Add(name, value);
			}
			catch (Exception innerException)
			{
				throw new InvalidOperationException("Expected identifier or '}'.", innerException);
			}
		}
		ParseToken('}', str, ref index);
		return markupExtension;
	}

	private static void ParseToken(char token, string str, ref int index)
	{
		if (str[index] == token)
		{
			index++;
			TrimWhiteSpace(str, ref index);
			return;
		}
		throw new InvalidOperationException("Expected " + token + ".");
	}

	private static string ParseIdentifier(string str, ref int index)
	{
		int num = index;
		while (index < str.Length)
		{
			char c = str[index];
			if (str[index] == '\\')
			{
				index += 2;
				if (index >= str.Length)
				{
					throw new InvalidOperationException("String may not end with '\\'.");
				}
			}
			else
			{
				if (char.IsWhiteSpace(c) || c == ',' || c == '{' || c == '}' || c == '=')
				{
					break;
				}
				index++;
			}
		}
		string text = UnescapeString(str.Substring(num, index - num));
		if (text.Length > 0)
		{
			TrimWhiteSpace(str, ref index);
			return text;
		}
		throw new InvalidOperationException("Expected identifier.");
	}

	private static void ParseAttribute(out string name, out object value, string str, ref int index)
	{
		name = ParseIdentifier(str, ref index);
		if (str[index] == '=')
		{
			ParseToken('=', str, ref index);
			if (str[index] == '{')
			{
				value = ParseMarkupExtension(str, ref index);
			}
			else
			{
				value = ParseIdentifier(str, ref index);
			}
		}
		else
		{
			value = string.Empty;
			TrimWhiteSpace(str, ref index);
		}
	}

	private static void TrimWhiteSpace(string str, ref int index)
	{
		while (index < str.Length && char.IsWhiteSpace(str[index]))
		{
			index++;
		}
	}

	private static string EscapeString(string toEscape)
	{
		return toEscape.Replace("\\", "\\\\").Replace(",", "\\,").Replace("{", "\\{")
			.Replace("}", "\\}")
			.Replace("=", "\\=")
			.Replace(" ", "\\ ")
			.Replace("\n", "\\\n");
	}

	private static string UnescapeString(string toUnescape)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < toUnescape.Length; i++)
		{
			if (toUnescape[i] == '\\')
			{
				i++;
			}
			stringBuilder.Append(toUnescape[i]);
		}
		return stringBuilder.ToString();
	}
}

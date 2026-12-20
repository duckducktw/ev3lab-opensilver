using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Newtonsoft.Json.Utilities;

internal static class JavaScriptUtils
{
	private const string EscapedUnicodeText = "!";

	internal static readonly bool[] SingleQuoteCharEscapeFlags;

	internal static readonly bool[] DoubleQuoteCharEscapeFlags;

	internal static readonly bool[] HtmlCharEscapeFlags;

	static JavaScriptUtils()
	{
		SingleQuoteCharEscapeFlags = new bool[128];
		DoubleQuoteCharEscapeFlags = new bool[128];
		HtmlCharEscapeFlags = new bool[128];
		IList<char> list = new List<char> { '\n', '\r', '\t', '\\', '\f', '\b' };
		for (int i = 0; i < 32; i++)
		{
			list.Add((char)i);
		}
		foreach (char item in list.Union(new char[1] { '\'' }))
		{
			SingleQuoteCharEscapeFlags[(uint)item] = true;
		}
		foreach (char item2 in list.Union(new char[1] { '"' }))
		{
			DoubleQuoteCharEscapeFlags[(uint)item2] = true;
		}
		foreach (char item3 in list.Union(new char[5] { '"', '\'', '<', '>', '&' }))
		{
			HtmlCharEscapeFlags[(uint)item3] = true;
		}
	}

	public static void WriteEscapedJavaScriptString(TextWriter writer, string s, char delimiter, bool appendDelimiters, bool[] charEscapeFlags, StringEscapeHandling stringEscapeHandling)
	{
		if (appendDelimiters)
		{
			writer.Write(delimiter);
		}
		if (s != null)
		{
			char[] array = null;
			char[] array2 = null;
			int num = 0;
			for (int i = 0; i < s.Length; i++)
			{
				char c = s[i];
				if (c < charEscapeFlags.Length && !charEscapeFlags[(uint)c])
				{
					continue;
				}
				string text;
				switch (c)
				{
				case '\t':
					text = "\\t";
					break;
				case '\n':
					text = "\\n";
					break;
				case '\r':
					text = "\\r";
					break;
				case '\f':
					text = "\\f";
					break;
				case '\b':
					text = "\\b";
					break;
				case '\\':
					text = "\\\\";
					break;
				case '\u0085':
					text = "\\u0085";
					break;
				case '\u2028':
					text = "\\u2028";
					break;
				case '\u2029':
					text = "\\u2029";
					break;
				default:
					if (c < charEscapeFlags.Length || stringEscapeHandling == StringEscapeHandling.EscapeNonAscii)
					{
						if (c == '\'' && stringEscapeHandling != StringEscapeHandling.EscapeHtml)
						{
							text = "\\'";
							break;
						}
						if (c == '"' && stringEscapeHandling != StringEscapeHandling.EscapeHtml)
						{
							text = "\\\"";
							break;
						}
						if (array2 == null)
						{
							array2 = new char[6];
						}
						StringUtils.ToCharAsUnicode(c, array2);
						text = "!";
					}
					else
					{
						text = null;
					}
					break;
				}
				if (text == null)
				{
					continue;
				}
				if (i > num)
				{
					if (array == null)
					{
						array = s.ToCharArray();
					}
					writer.Write(array, num, i - num);
				}
				num = i + 1;
				if (!string.Equals(text, "!"))
				{
					writer.Write(text);
				}
				else
				{
					writer.Write(array2);
				}
			}
			if (num == 0)
			{
				writer.Write(s);
			}
			else
			{
				if (array == null)
				{
					array = s.ToCharArray();
				}
				writer.Write(array, num, s.Length - num);
			}
		}
		if (appendDelimiters)
		{
			writer.Write(delimiter);
		}
	}

	public static string ToEscapedJavaScriptString(string value)
	{
		return ToEscapedJavaScriptString(value, '"', appendDelimiters: true);
	}

	public static string ToEscapedJavaScriptString(string value, char delimiter, bool appendDelimiters)
	{
		using StringWriter stringWriter = StringUtils.CreateStringWriter(StringUtils.GetLength(value) ?? 16);
		WriteEscapedJavaScriptString(stringWriter, value, delimiter, appendDelimiters, (delimiter == '"') ? DoubleQuoteCharEscapeFlags : SingleQuoteCharEscapeFlags, StringEscapeHandling.Default);
		return stringWriter.ToString();
	}
}

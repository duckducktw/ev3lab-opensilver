using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace CodePlex.XPathParser;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[SuppressMessage("Microsoft.Usage", "CA2237:MarkISerializableTypesWithSerializable", Justification = "thisexceptionisnotserialized")]
[SuppressMessage("Microsoft.Design", "CA1032:ImplementStandardExceptionConstructors", Justification = "this exception is not serialized")]
public class XPathParserException : Exception
{
	private enum TrimType
	{
		Left,
		Right,
		Middle
	}

	private string _queryString;

	private int _startChar;

	private int _endChar;

	public int EndChar
	{
		get
		{
			return _endChar;
		}
		set
		{
			_endChar = value;
		}
	}

	public int StartChar
	{
		get
		{
			return _startChar;
		}
		set
		{
			_startChar = value;
		}
	}

	public string QueryString
	{
		get
		{
			return _queryString;
		}
		set
		{
			_queryString = value;
		}
	}

	public XPathParserException()
	{
	}

	public XPathParserException(string message)
		: base(message)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "e", Justification = "TODO")]
	public XPathParserException(string message, Exception e)
		: base(message, e)
	{
	}

	public XPathParserException(string queryString, int startChar, int endChar, string message)
		: base(message)
	{
		_queryString = queryString;
		_startChar = startChar;
		_endChar = endChar;
	}

	private static void AppendTrimmed(StringBuilder sb, string value, int startIndex, int count, TrimType trimType)
	{
		if (count <= 32)
		{
			sb.Append(value, startIndex, count);
			return;
		}
		switch (trimType)
		{
		case TrimType.Left:
			sb.Append("...");
			sb.Append(value, startIndex + count - 32, 32);
			break;
		case TrimType.Right:
			sb.Append(value, startIndex, 32);
			sb.Append("...");
			break;
		case TrimType.Middle:
			sb.Append(value, startIndex, 16);
			sb.Append("...");
			sb.Append(value, startIndex + count - 16, 16);
			break;
		}
	}

	internal string MarkOutError()
	{
		if (_queryString == null || _queryString.Trim(new char[1] { ' ' }).Length == 0)
		{
			return null;
		}
		int num = _endChar - _startChar;
		StringBuilder stringBuilder = new StringBuilder();
		AppendTrimmed(stringBuilder, _queryString, 0, _startChar, TrimType.Left);
		if (num > 0)
		{
			stringBuilder.Append(" -->");
			AppendTrimmed(stringBuilder, _queryString, _startChar, num, TrimType.Middle);
		}
		stringBuilder.Append("<-- ");
		AppendTrimmed(stringBuilder, _queryString, _endChar, _queryString.Length - _endChar, TrimType.Right);
		return stringBuilder.ToString();
	}

	private string FormatDetailedMessage()
	{
		string text = Message;
		string text2 = MarkOutError();
		if (text2 != null && text2.Length > 0)
		{
			if (text.Length > 0)
			{
				text += Environment.NewLine;
			}
			text += text2;
		}
		return text;
	}

	public override string ToString()
	{
		string text = GetType().FullName;
		string text2 = FormatDetailedMessage();
		if (text2 != null && text2.Length > 0)
		{
			text = text + ": " + text2;
		}
		if (StackTrace != null)
		{
			text = text + Environment.NewLine + StackTrace;
		}
		return text;
	}
}

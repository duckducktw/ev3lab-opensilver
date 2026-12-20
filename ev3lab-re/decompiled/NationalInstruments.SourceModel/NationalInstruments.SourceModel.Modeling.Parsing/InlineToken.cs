using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public struct InlineToken(InlineTokenType type, string text, int start, int end)
{
	private InlineTokenType _tokenType = type;

	private string _text = text;

	private int _start = start;

	private int _end = end;

	public InlineTokenType TokenType => _tokenType;

	public string Text => _text;

	public int Start => _start;

	public int End => _end;

	public override bool Equals(object obj)
	{
		if (obj is InlineToken inlineToken)
		{
			if (_tokenType == inlineToken._tokenType && _text == inlineToken._text && _start == inlineToken._start)
			{
				return _end == inlineToken._end;
			}
			return false;
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(InlineToken lhs, InlineToken rhs)
	{
		return lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(InlineToken lhs, InlineToken rhs)
	{
		return !lhs.Equals(rhs);
	}
}

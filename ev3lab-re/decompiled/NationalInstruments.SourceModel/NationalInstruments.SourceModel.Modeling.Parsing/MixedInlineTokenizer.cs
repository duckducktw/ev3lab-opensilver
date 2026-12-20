using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Text;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tokenizer", Justification = "TODO")]
public sealed class MixedInlineTokenizer : IDisposable
{
	private TextReader TextReader { get; set; }

	private bool Peeked { get; set; }

	private InlineToken PeekedToken { get; set; }

	private int Count { get; set; }

	private bool InterpretIdentifiersAsNumerics { get; set; }

	public bool IsAtEnd
	{
		get
		{
			int num = TextReader.Peek();
			while (num != -1 && char.IsWhiteSpace((char)num))
			{
				TextReader.Read();
				num = TextReader.Peek();
			}
			if (TextReader.Peek() != -1)
			{
				return false;
			}
			return true;
		}
	}

	public MixedInlineTokenizer(TextReader textReader)
	{
		textReader.VerifyArgumentIsNotNull("textReader");
		TextReader = textReader;
		InterpretIdentifiersAsNumerics = false;
	}

	public MixedInlineTokenizer(Stream stream)
	{
		stream.VerifyArgumentIsNotNull("stream");
		TextReader = new StreamReader(stream);
		InterpretIdentifiersAsNumerics = false;
	}

	public MixedInlineTokenizer(string text)
		: this(text, InlineConverterModes.None)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "tokenizer", Justification = "TODO")]
	public MixedInlineTokenizer(string text, InlineConverterModes tokenizerMode)
	{
		text.VerifyArgumentIsNotNull("text");
		TextReader = new StringReader(text);
		InterpretIdentifiersAsNumerics = (tokenizerMode & InlineConverterModes.InterpretNumericIdentifiers) == InlineConverterModes.InterpretNumericIdentifiers;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public InlineToken ReadToken()
	{
		if (Peeked)
		{
			Peeked = false;
			return PeekedToken;
		}
		int count = Count;
		int num = Read();
		if (num != -1 && char.IsWhiteSpace((char)num))
		{
			while (num != -1 && char.IsWhiteSpace((char)num))
			{
				num = Read();
			}
		}
		if (num == -1)
		{
			return new InlineToken(InlineTokenType.EndOfStream, string.Empty, Count, Count);
		}
		if ((ushort)num == 58)
		{
			return new InlineToken(InlineTokenType.Colon, ":", count, Count);
		}
		if ((ushort)num == 96)
		{
			return new InlineToken(InlineTokenType.Backquote, "`", count, Count);
		}
		if ((ushort)num == 40)
		{
			return new InlineToken(InlineTokenType.ParenthesisBegin, "(", count, Count);
		}
		if ((ushort)num == 41)
		{
			return new InlineToken(InlineTokenType.ParenthesisEnd, ")", count, Count);
		}
		if ((ushort)num == 123)
		{
			return new InlineToken(InlineTokenType.CurlyBracketBegin, "{", count, Count);
		}
		if ((ushort)num == 125)
		{
			return new InlineToken(InlineTokenType.CurlyBracketEnd, "}", count, Count);
		}
		if ((ushort)num == 91)
		{
			return new InlineToken(InlineTokenType.SquareBracketBegin, "[", count, Count);
		}
		if ((ushort)num == 93)
		{
			return new InlineToken(InlineTokenType.SquareBracketEnd, "]", count, Count);
		}
		if ((ushort)num == 60)
		{
			return new InlineToken(InlineTokenType.AngleBracketBegin, "<", count, Count);
		}
		if ((ushort)num == 62)
		{
			return new InlineToken(InlineTokenType.AngleBracketEnd, ">", count, Count);
		}
		if ((ushort)num == 35)
		{
			return new InlineToken(InlineTokenType.PoundSign, "#", count, Count);
		}
		if ((ushort)num == 44)
		{
			return new InlineToken(InlineTokenType.Comma, ",", count, Count);
		}
		if ((ushort)num == 46)
		{
			if (char.IsDigit((char)TextReader.Peek()))
			{
				return ReadNumber(num);
			}
			if ((ushort)TextReader.Peek() == 46)
			{
				Read();
				return new InlineToken(InlineTokenType.Range, "..", count, Count);
			}
			return new InlineToken(InlineTokenType.Period, ".", count, Count);
		}
		if ((ushort)num == 59)
		{
			return new InlineToken(InlineTokenType.SemiColon, ";", count, Count);
		}
		if ((ushort)num == 61)
		{
			return new InlineToken(InlineTokenType.Equals, "=", count, Count);
		}
		if ((ushort)num == 39)
		{
			num = Read();
			int num2 = ReadLiteralCharacter(num);
			num = Read();
			if (num != 39)
			{
				throw new InvalidTokenException("missing ''' from literal character", count, Count);
			}
			return new InlineToken(InlineTokenType.LiteralCharacter, new string((char)num2, 1), count, Count);
		}
		if ((ushort)num == 34)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (num = Read(); num != 34; num = Read())
			{
				num = ReadLiteralCharacter(num);
				stringBuilder.Append((char)num);
			}
			return new InlineToken(InlineTokenType.LiteralString, stringBuilder.ToString(), count, Count);
		}
		if ((ushort)num == 45 || (ushort)num == 43 || char.IsNumber((char)num))
		{
			return ReadNumber(num);
		}
		if (char.IsLetter((char)num) || (ushort)num == 95 || (ushort)num == 92)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			if ((ushort)num == 92)
			{
				num = Read();
				switch (num)
				{
				case 114:
					num = 13;
					break;
				case 110:
					num = 10;
					break;
				default:
					if (!QualifiedName.IsEscapableChar(first: true, num))
					{
						throw new InvalidTokenException("cannot end an identifier with '\\'", count, Count);
					}
					break;
				}
			}
			stringBuilder2.Append((char)num);
			num = TextReader.Peek();
			while (num != -1 && (char.IsLetterOrDigit((char)num) || (ushort)num == 95 || (ushort)num == 92))
			{
				num = Read();
				if (num == 92)
				{
					num = Read();
					switch (num)
					{
					case -1:
						throw new InvalidTokenException("cannot end an identifier with '\\'", count, Count);
					case 114:
						num = 13;
						stringBuilder2.Append((char)num);
						break;
					case 110:
						num = 10;
						stringBuilder2.Append((char)num);
						break;
					default:
						if (QualifiedName.IsEscapableChar(first: false, num))
						{
							stringBuilder2.Append((char)num);
							break;
						}
						throw new InvalidTokenException("invalid escaped character in identifier", count, Count);
					}
				}
				else
				{
					if (!QualifiedName.IsIdentifierChar(first: false, num))
					{
						throw new InvalidTokenException("invalid character in identifier", count, Count);
					}
					stringBuilder2.Append((char)num);
				}
				num = TextReader.Peek();
			}
			string text = stringBuilder2.ToString();
			if (string.Compare(text, "true", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return new InlineToken(InlineTokenType.LiteralTrue, text, count, Count);
			}
			if (string.Compare(text, "false", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return new InlineToken(InlineTokenType.LiteralFalse, text, count, Count);
			}
			if (InterpretIdentifiersAsNumerics)
			{
				if (string.Equals(text, CultureInfo.InvariantCulture.NumberFormat.NaNSymbol, StringComparison.Ordinal))
				{
					return new InlineToken(InlineTokenType.LiteralDouble, text, count, Count);
				}
				if (string.Equals(text, CultureInfo.InvariantCulture.NumberFormat.PositiveInfinitySymbol, StringComparison.Ordinal))
				{
					return new InlineToken(InlineTokenType.LiteralDouble, text, count, Count);
				}
			}
			return new InlineToken(InlineTokenType.Identifier, text, count, Count);
		}
		throw new InvalidTokenException(string.Format(CultureInfo.InvariantCulture, "invalid token character '{0}'", new object[1] { (char)num }), count, Count);
	}

	private int ReadLiteralCharacter(int c)
	{
		switch (c)
		{
		case -1:
			throw new InvalidTokenException("end of stream in the middle of a literal string", Count, Count);
		case 92:
			c = Read();
			switch (c)
			{
			case 34:
				return 34;
			case 92:
				return 92;
			case 48:
				return 0;
			case 97:
				return 7;
			case 98:
				return 8;
			case 102:
				return 12;
			case 110:
				return 10;
			case 114:
				return 13;
			case 116:
				return 9;
			case 118:
				return 11;
			case 117:
			{
				int num2 = Read();
				int num3 = Read();
				int num4 = Read();
				int num5 = Read();
				ThrowIfNotDigit(num2);
				ThrowIfNotDigit(num3);
				ThrowIfNotDigit(num4);
				ThrowIfNotDigit(num5);
				return (num2 - 48) * 16 * 16 * 16 + (num3 - 48) * 16 * 16 + (num4 - 48) * 16 + (num5 - 48);
			}
			case 120:
			{
				int num = Read();
				if (num == 110)
				{
				}
				break;
			}
			default:
				throw new InvalidTokenException("unknown escape sequence", Count, Count);
			case 85:
				break;
			}
			break;
		}
		return c;
	}

	public InlineTokenType PeekTokenType()
	{
		return PeekToken().TokenType;
	}

	public InlineToken PeekToken()
	{
		if (!Peeked)
		{
			PeekedToken = ReadToken();
			Peeked = true;
		}
		return PeekedToken;
	}

	public void EatToken()
	{
		ReadToken();
	}

	public void EatToken(InlineTokenType expectedTokenType)
	{
		int count = Count;
		if (ReadToken().TokenType != expectedTokenType)
		{
			throw new InvalidTokenException("unexpected token type", count, Count);
		}
	}

	public void SkipToToken(InlineTokenType inlineTokenType)
	{
		InlineToken inlineToken;
		do
		{
			inlineToken = ReadToken();
		}
		while (inlineToken.TokenType != inlineTokenType && inlineToken.TokenType != InlineTokenType.EndOfStream);
	}

	private int Read()
	{
		int num = TextReader.Read();
		if (num != -1)
		{
			Count++;
		}
		return num;
	}

	private void ThrowIfNotDigit(int x1)
	{
		if (x1 == -1 || !char.IsDigit((char)x1))
		{
			throw new InvalidTokenException("invalid unicode escape character", Count, Count);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public void Dispose(bool disposing)
	{
		if (disposing && TextReader != null)
		{
			TextReader.Dispose();
			TextReader = null;
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private InlineToken ReadNumber(int c)
	{
		int count = Count;
		if (((char)c).ToString() == ".")
		{
			string text = ReadFloatingPointPart(c, out var tokenType);
			return new InlineToken(tokenType, text, count, Count);
		}
		if ((ushort)c == 45 || (ushort)c == 43)
		{
			char c2 = (char)c;
			c = TextReader.Peek();
			if (((char)c).ToString() == ".")
			{
				c = Read();
				string text2 = ReadFloatingPointPart(c, out var tokenType2);
				return new InlineToken(tokenType2, c2 + text2, count, Count);
			}
			if (char.IsDigit((char)c))
			{
				c = Read();
				string text3 = ReadNumberWithoutSign(c, out var tokenType3);
				return new InlineToken(tokenType3, c2 + text3, count, Count);
			}
			if (InterpretIdentifiersAsNumerics)
			{
				InlineToken inlineToken = ReadToken();
				bool flag = string.Equals(inlineToken.Text, CultureInfo.InvariantCulture.NumberFormat.PositiveInfinitySymbol) || (string.Equals(inlineToken.Text, CultureInfo.InvariantCulture.NumberFormat.PositiveInfinitySymbol.Substring(1)) && CultureInfo.InvariantCulture.NumberFormat.PositiveInfinitySymbol[0] == '+');
				if ((inlineToken.TokenType == InlineTokenType.LiteralDouble || inlineToken.TokenType == InlineTokenType.Identifier) && flag)
				{
					if (c2 == '-')
					{
						return new InlineToken(InlineTokenType.LiteralDouble, CultureInfo.InvariantCulture.NumberFormat.NegativeInfinitySymbol, inlineToken.Start, inlineToken.End);
					}
					return new InlineToken(InlineTokenType.LiteralDouble, CultureInfo.InvariantCulture.NumberFormat.PositiveInfinitySymbol, inlineToken.Start, inlineToken.End);
				}
				throw new InvalidTokenException("expected Infinity after - or +", inlineToken.Start, inlineToken.End);
			}
		}
		else
		{
			if (c == 48)
			{
				c = TextReader.Peek();
				if (c == -1)
				{
					return new InlineToken(InlineTokenType.LiteralInteger, "0", count, Count);
				}
				if ((ushort)c == 120 || (ushort)c == 88)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append('0');
					stringBuilder.Append((char)Read());
					c = TextReader.Peek();
					while (c != -1 && (char.IsDigit((char)c) || (c >= 65 && c <= 70) || (c >= 97 && c <= 102)))
					{
						stringBuilder.Append((char)TextReader.Read());
						c = TextReader.Peek();
					}
					string text4 = stringBuilder.ToString();
					if (text4.Length < 3)
					{
						throw new InvalidTokenException("invalid hexadecimal number");
					}
					return new InlineToken(InlineTokenType.LiteralHexInteger, stringBuilder.ToString(), count, Count);
				}
				if (char.IsDigit((char)c))
				{
					c = TextReader.Read();
					string text5 = ReadNumberWithoutSign(c, out var tokenType4);
					return new InlineToken(tokenType4, "0" + text5, count, Count);
				}
				if (c == 46)
				{
					c = TextReader.Read();
					string text6 = ReadFloatingPointPart(c, out var tokenType5);
					return new InlineToken(tokenType5, "0" + text6, count, Count);
				}
				return new InlineToken(InlineTokenType.LiteralInteger, "0", count, Count);
			}
			if (char.IsDigit((char)c))
			{
				string text7 = ReadNumberWithoutSign(c, out var tokenType6);
				return new InlineToken(tokenType6, text7, count, Count);
			}
		}
		throw new InvalidTokenException("invalid number", count, Count);
	}

	private string ReadNumberWithoutSign(int c, out InlineTokenType tokenType)
	{
		if (!char.IsDigit((char)c))
		{
			throw new InvalidTokenException("invalid number", Count, Count);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((char)c);
		c = TextReader.Peek();
		while (c != -1 && char.IsDigit((char)c))
		{
			stringBuilder.Append((char)Read());
			c = TextReader.Peek();
		}
		if (c == -1)
		{
			tokenType = InlineTokenType.LiteralInteger;
			return stringBuilder.ToString();
		}
		if (((char)c).ToString() == ".")
		{
			c = Read();
			string text = ReadFloatingPointPart(c, out tokenType);
			return stringBuilder.ToString() + text;
		}
		if ((ushort)c == 101 || (ushort)c == 69)
		{
			c = Read();
			tokenType = InlineTokenType.LiteralDouble;
			stringBuilder.Append(ReadNumberExponent(c));
		}
		else
		{
			if ((ushort)c == 108 || (ushort)c == 76)
			{
				stringBuilder.Append((char)Read());
				tokenType = InlineTokenType.LiteralLong;
				return stringBuilder.ToString();
			}
			if ((ushort)c == 102 || (ushort)c == 70)
			{
				stringBuilder.Append((char)Read());
				tokenType = InlineTokenType.LiteralFloat;
				return stringBuilder.ToString();
			}
			if ((ushort)c == 100 || (ushort)c == 68)
			{
				stringBuilder.Append((char)Read());
				tokenType = InlineTokenType.LiteralDouble;
				return stringBuilder.ToString();
			}
			tokenType = InlineTokenType.LiteralInteger;
		}
		return stringBuilder.ToString();
	}

	private string ReadFloatingPointPart(int c, out InlineTokenType tokenType)
	{
		int count = Count;
		if (((char)c).ToString() != ".")
		{
			throw new InvalidTokenException("expected numeric seperator for a floating point number", Count, Count);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((char)c);
		c = TextReader.Peek();
		if (c == -1)
		{
			throw new InvalidTokenException("expected a number after numeric seperator, got end of stream", count, Count);
		}
		if (!char.IsDigit((char)c))
		{
			throw new InvalidTokenException("expected a number after numeric seperator", count, Count);
		}
		while (c != -1 && char.IsDigit((char)c))
		{
			stringBuilder.Append((char)Read());
			c = TextReader.Peek();
		}
		if (c == -1)
		{
			tokenType = InlineTokenType.LiteralDouble;
			return stringBuilder.ToString();
		}
		if ((ushort)c == 101 || (ushort)c == 69)
		{
			c = Read();
			stringBuilder.Append(ReadNumberExponent(c));
		}
		c = TextReader.Peek();
		if (c == -1)
		{
			tokenType = InlineTokenType.LiteralDouble;
			return stringBuilder.ToString();
		}
		if ((ushort)c == 102 || (ushort)c == 70)
		{
			stringBuilder.Append((char)Read());
			tokenType = InlineTokenType.LiteralFloat;
			return stringBuilder.ToString();
		}
		if ((ushort)c == 100 || (ushort)c == 68)
		{
			stringBuilder.Append((char)Read());
			tokenType = InlineTokenType.LiteralDouble;
			return stringBuilder.ToString();
		}
		tokenType = InlineTokenType.LiteralDouble;
		return stringBuilder.ToString();
	}

	private string ReadNumberExponent(int c)
	{
		int count = Count;
		if ((ushort)c != 101 && (ushort)c != 69)
		{
			throw new InvalidTokenException("expected 'e' or 'E' of an floating point exponent", count, Count);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((char)c);
		c = TextReader.Peek();
		if ((ushort)c == 45 || (ushort)c == 43)
		{
			stringBuilder.Append((char)Read());
		}
		c = TextReader.Peek();
		if (c == -1 || !char.IsDigit((char)c))
		{
			throw new InvalidTokenException("expected exponent number", count, Count);
		}
		while (c != -1 && char.IsDigit((char)c))
		{
			stringBuilder.Append((char)Read());
			c = TextReader.Peek();
		}
		return stringBuilder.ToString();
	}
}

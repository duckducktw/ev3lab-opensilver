using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public sealed class MixedInlineParser : IDisposable
{
	private MixedInlineTokenizer _tokenizer;

	public MixedInlineParser(TextReader textReader)
	{
		textReader.VerifyArgumentIsNotNull("textReader");
		_tokenizer = new MixedInlineTokenizer(textReader);
	}

	public MixedInlineParser(string text)
		: this(text, InlineConverterModes.None)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "tokenizer", Justification = "TODO")]
	public MixedInlineParser(string text, InlineConverterModes tokenizerMode)
	{
		text.VerifyArgumentIsNotNull("text");
		_tokenizer = new MixedInlineTokenizer(text, tokenizerMode);
	}

	public MixedInlineParser(Stream stream)
	{
		stream.VerifyArgumentIsNotNull("stream");
		_tokenizer = new MixedInlineTokenizer(stream);
	}

	public InlineNode Parse()
	{
		InlineNode inlineNode = ParseInferredArrayLiteral();
		InlineToken inlineToken = _tokenizer.PeekToken();
		if (inlineToken.TokenType == InlineTokenType.Colon)
		{
			inlineToken = _tokenizer.ReadToken();
			InlineNode inlineNode2 = ParseDataType();
			return new InlineTypedData(inlineNode.Start, inlineNode2.End, inlineNode, inlineNode2);
		}
		if (inlineToken.TokenType != InlineTokenType.EndOfStream)
		{
			throw new InvalidParseException("expected end of stream, but got another token");
		}
		return inlineNode;
	}

	private InlineNode ParseInferredArrayLiteral()
	{
		InlineNode inlineNode = ParseRangeLiteral();
		InlineToken inlineToken = _tokenizer.PeekToken();
		if (inlineToken.TokenType == InlineTokenType.Comma)
		{
			List<InlineNode> list = new List<InlineNode>();
			list.Add(inlineNode);
			while (inlineToken.TokenType == InlineTokenType.Comma)
			{
				inlineToken = _tokenizer.ReadToken();
				InlineNode item = ParseRangeLiteral();
				list.Add(item);
				inlineToken = _tokenizer.PeekToken();
			}
			return new InlineArrayLiteral(inlineNode.Start, list.Last().End, list);
		}
		return inlineNode;
	}

	private InlineNode ParseExplicitArrayLiteral()
	{
		InlineToken inlineToken = _tokenizer.ReadToken();
		int start = inlineToken.Start;
		if (inlineToken.TokenType != InlineTokenType.SquareBracketBegin)
		{
			throw new InvalidParseException("expected '['", start, inlineToken.End);
		}
		List<InlineNode> list = new List<InlineNode>();
		while (true)
		{
			inlineToken = _tokenizer.PeekToken();
			if (inlineToken.TokenType == InlineTokenType.EndOfStream)
			{
				throw new InvalidParseException("end of stream in array");
			}
			if (inlineToken.TokenType == InlineTokenType.SquareBracketEnd)
			{
				_tokenizer.EatToken();
				return new InlineArrayLiteral(start, inlineToken.End, list);
			}
			list.Add(ParseRangeLiteral());
			inlineToken = _tokenizer.PeekToken();
			if (inlineToken.TokenType == InlineTokenType.SquareBracketEnd)
			{
				_tokenizer.EatToken();
				return new InlineArrayLiteral(start, inlineToken.End, list);
			}
			if (inlineToken.TokenType != InlineTokenType.Comma)
			{
				break;
			}
			_tokenizer.EatToken();
		}
		throw new InvalidParseException("expected ',' or ']' in array");
	}

	private InlineNode ParseMultiDimensionalArrayLiteral()
	{
		InlineToken inlineToken = _tokenizer.ReadToken();
		int start = inlineToken.Start;
		if (inlineToken.TokenType != InlineTokenType.PoundSign)
		{
			throw new InvalidParseException("expected '#'", start, inlineToken.End);
		}
		InlineListLiteral inlineListLiteral = (InlineListLiteral)ParseListLiteral();
		InlineArrayLiteral inlineArrayLiteral = (InlineArrayLiteral)ParseExplicitArrayLiteral();
		return new InlineMultiDimensionalArrayLiteral(start, inlineArrayLiteral.End, inlineListLiteral.Nodes, inlineArrayLiteral.Nodes);
	}

	private InlineNode ParseRangeLiteral()
	{
		if (_tokenizer.PeekToken().TokenType == InlineTokenType.Range)
		{
			InlineToken inlineToken = _tokenizer.ReadToken();
			InlineNode inlineNode = ParseLiteral();
			return new InlineRangeLiteral(inlineToken.Start, inlineNode.End, null, inlineNode);
		}
		InlineNode inlineNode2 = ParseLiteral();
		if (_tokenizer.PeekToken().TokenType == InlineTokenType.Range)
		{
			_tokenizer.EatToken();
			InlineNode inlineNode3 = ParseLiteral();
			return new InlineRangeLiteral(inlineNode2.Start, inlineNode3.End, inlineNode2, inlineNode3);
		}
		return inlineNode2;
	}

	private InlineNode ParseLiteral()
	{
		InlineToken inlineToken = _tokenizer.PeekToken();
		switch (inlineToken.TokenType)
		{
		case InlineTokenType.AngleBracketBegin:
			return ParseEnumerationLiteral();
		case InlineTokenType.CurlyBracketBegin:
			return ParseClusterLiteral();
		case InlineTokenType.Identifier:
			return ParseDataType();
		case InlineTokenType.LiteralCharacter:
		case InlineTokenType.LiteralDouble:
		case InlineTokenType.LiteralFalse:
		case InlineTokenType.LiteralFloat:
		case InlineTokenType.LiteralHexInteger:
		case InlineTokenType.LiteralInteger:
		case InlineTokenType.LiteralLong:
		case InlineTokenType.LiteralShort:
		case InlineTokenType.LiteralString:
		case InlineTokenType.LiteralTrue:
			return ParsePrimitiveLiteral();
		case InlineTokenType.ParenthesisBegin:
			return ParseListLiteral();
		case InlineTokenType.SquareBracketBegin:
			return ParseExplicitArrayLiteral();
		case InlineTokenType.PoundSign:
			return ParseMultiDimensionalArrayLiteral();
		case InlineTokenType.EndOfStream:
			return new InlineEmptyNode(inlineToken.Start, inlineToken.End);
		default:
			throw new InvalidParseException("unexpected input", inlineToken.Start, inlineToken.End);
		}
	}

	private InlineNode ParseListLiteral()
	{
		InlineToken inlineToken = _tokenizer.ReadToken();
		if (inlineToken.TokenType != InlineTokenType.ParenthesisBegin)
		{
			throw new InvalidParseException("expected '('", inlineToken.Start, inlineToken.End);
		}
		int start = inlineToken.Start;
		List<InlineNode> list = new List<InlineNode>();
		while (true)
		{
			inlineToken = _tokenizer.PeekToken();
			if (inlineToken.TokenType == InlineTokenType.EndOfStream)
			{
				throw new InvalidParseException("end of stream in list");
			}
			if (inlineToken.TokenType == InlineTokenType.ParenthesisEnd)
			{
				_tokenizer.EatToken();
				return new InlineListLiteral(start, inlineToken.End, list);
			}
			list.Add(ParseRangeLiteral());
			inlineToken = _tokenizer.PeekToken();
			if (inlineToken.TokenType == InlineTokenType.ParenthesisEnd)
			{
				_tokenizer.EatToken();
				return new InlineListLiteral(start, inlineToken.End, list);
			}
			if (inlineToken.TokenType != InlineTokenType.Comma)
			{
				break;
			}
			_tokenizer.EatToken();
		}
		throw new InvalidParseException("expected ',' or ')' in array");
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private InlineNode ParseClusterLiteral()
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private InlineNode ParseEnumerationLiteral()
	{
		throw new NotImplementedException();
	}

	private InlineNode ParseDataType()
	{
		return ParseArrayDataType();
	}

	private InlineNode ParseArrayDataType()
	{
		InlineScalarDataType inlineScalarDataType = ParseScalarDataType();
		InlineNode inlineNode = inlineScalarDataType;
		while (_tokenizer.PeekTokenType() == InlineTokenType.SquareBracketBegin)
		{
			_tokenizer.EatToken();
			int num = 1;
			InlineToken inlineToken = _tokenizer.ReadToken();
			while (inlineToken.TokenType != InlineTokenType.SquareBracketEnd)
			{
				if (inlineToken.TokenType != InlineTokenType.Comma)
				{
					throw new InvalidParseException("expected ','", inlineScalarDataType.Start, inlineToken.End);
				}
				num++;
				inlineToken = _tokenizer.ReadToken();
			}
			inlineNode = new InlineArrayDataType(inlineScalarDataType.Start, inlineToken.End, inlineNode, num);
		}
		return inlineNode;
	}

	private InlineScalarDataType ParseScalarDataType()
	{
		InlineToken inlineToken = _tokenizer.ReadToken();
		if (inlineToken.TokenType != InlineTokenType.Identifier)
		{
			throw new InvalidParseException("expected identifier", inlineToken.Start, inlineToken.End);
		}
		int start = inlineToken.Start;
		List<string> list = new List<string>();
		list.Add(inlineToken.Text);
		inlineToken = _tokenizer.PeekToken();
		while (inlineToken.TokenType == InlineTokenType.Colon)
		{
			_tokenizer.ReadToken();
			inlineToken = _tokenizer.ReadToken();
			if (inlineToken.TokenType != InlineTokenType.Identifier)
			{
				throw new InvalidParseException("expected identifier", inlineToken.Start, inlineToken.End);
			}
			list.Add(inlineToken.Text);
			inlineToken = _tokenizer.PeekToken();
		}
		List<InlineNode> list2 = null;
		if (inlineToken.TokenType == InlineTokenType.Backquote)
		{
			_tokenizer.ReadToken();
			list2 = new List<InlineNode>();
			inlineToken = _tokenizer.ReadToken();
			if (inlineToken.TokenType != InlineTokenType.LiteralInteger)
			{
				throw new InvalidParseException("expected integer", start, inlineToken.End);
			}
			int num = int.Parse(inlineToken.Text, CultureInfo.InvariantCulture);
			inlineToken = _tokenizer.ReadToken();
			if (inlineToken.TokenType != InlineTokenType.SquareBracketBegin)
			{
				throw new InvalidParseException("expected '['", start, inlineToken.End);
			}
			for (int i = 0; i < num; i++)
			{
				inlineToken = _tokenizer.ReadToken();
				if (inlineToken.TokenType != InlineTokenType.SquareBracketBegin)
				{
					throw new InvalidParseException("expected '['", start, inlineToken.End);
				}
				InlineNode item = ParseDataType();
				list2.Add(item);
				inlineToken = _tokenizer.ReadToken();
				if (inlineToken.TokenType != InlineTokenType.SquareBracketEnd)
				{
					throw new InvalidParseException("expected ']'", start, inlineToken.End);
				}
				if (_tokenizer.PeekToken().TokenType == InlineTokenType.Comma)
				{
					_tokenizer.ReadToken();
				}
			}
			inlineToken = _tokenizer.ReadToken();
			if (inlineToken.TokenType != InlineTokenType.SquareBracketEnd)
			{
				throw new InvalidParseException("expected ']'", start, inlineToken.End);
			}
		}
		return new InlineScalarDataType(start, inlineToken.End, new QualifiedName(list.ToArray()), list2);
	}

	private InlineScalarLiteral ParsePrimitiveLiteral()
	{
		InlineToken inlineToken = _tokenizer.ReadToken();
		switch (inlineToken.TokenType)
		{
		case InlineTokenType.LiteralCharacter:
			return new InlineScalarLiteral(inlineToken.Start, inlineToken.End, inlineToken.Text[0].ToString(), InlineScalarHints.String);
		case InlineTokenType.LiteralDouble:
		{
			string text3 = (inlineToken.Text.EndsWith("d", StringComparison.OrdinalIgnoreCase) ? inlineToken.Text.Substring(0, inlineToken.Text.Length - 1) : inlineToken.Text);
			return new InlineScalarLiteral(inlineToken.Start, inlineToken.End, text3, InlineScalarHints.Double);
		}
		case InlineTokenType.LiteralFloat:
		{
			string text2 = (inlineToken.Text.EndsWith("f", StringComparison.OrdinalIgnoreCase) ? inlineToken.Text.Substring(0, inlineToken.Text.Length - 1) : inlineToken.Text);
			return new InlineScalarLiteral(inlineToken.Start, inlineToken.End, text2, InlineScalarHints.Single);
		}
		case InlineTokenType.LiteralHexInteger:
		{
			string text4 = inlineToken.Text.Substring(2);
			text4 = (text4.EndsWith("l", StringComparison.OrdinalIgnoreCase) ? text4.Substring(0, inlineToken.Text.Length - 1) : text4);
			return new InlineScalarLiteral(inlineToken.Start, inlineToken.End, text4, InlineScalarHints.Hex);
		}
		case InlineTokenType.LiteralLong:
		{
			string text = (inlineToken.Text.EndsWith("l", StringComparison.OrdinalIgnoreCase) ? inlineToken.Text.Substring(0, inlineToken.Text.Length - 1) : inlineToken.Text);
			return new InlineScalarLiteral(inlineToken.Start, inlineToken.End, text, InlineScalarHints.Long);
		}
		case InlineTokenType.LiteralInteger:
			return new InlineScalarLiteral(inlineToken.Start, inlineToken.End, inlineToken.Text);
		case InlineTokenType.LiteralString:
			return new InlineScalarLiteral(inlineToken.Start, inlineToken.End, inlineToken.Text, InlineScalarHints.String);
		case InlineTokenType.LiteralFalse:
			return new InlineScalarLiteral(inlineToken.Start, inlineToken.End, "false", InlineScalarHints.False);
		case InlineTokenType.LiteralTrue:
			return new InlineScalarLiteral(inlineToken.Start, inlineToken.End, "true", InlineScalarHints.True);
		default:
			throw new InvalidParseException("expected literal", inlineToken.Start, inlineToken.End);
		}
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
		_tokenizer.Dispose();
	}
}

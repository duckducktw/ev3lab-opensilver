using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public enum InlineTokenType
{
	Invalid,
	AngleBracketBegin,
	AngleBracketEnd,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Backquote", Justification = "TODO")]
	Backquote,
	Colon,
	Comma,
	CurlyBracketBegin,
	CurlyBracketEnd,
	EndOfStream,
	Equals,
	Identifier,
	LiteralCharacter,
	LiteralDouble,
	LiteralFalse,
	LiteralFloat,
	LiteralHexInteger,
	LiteralInteger,
	LiteralLong,
	LiteralShort,
	LiteralString,
	LiteralTrue,
	ParenthesisBegin,
	ParenthesisEnd,
	Period,
	PoundSign,
	Range,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SemiColon", Justification = "TODO")]
	SemiColon,
	SquareBracketBegin,
	SquareBracketEnd
}

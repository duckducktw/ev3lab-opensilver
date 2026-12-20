using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CodePlex.XPathParser;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal sealed class XPathScanner
{
	private string _xpathExpr;

	private int _curIndex;

	private char _curChar;

	private TokenKind _kind;

	private string _name;

	private string _prefix;

	private string _stringValue;

	private bool _canBeFunction;

	private int _tokenStart;

	private int _prevTokenEnd;

	private TokenKind _prevKind;

	private XPathAxis _axis;

	private static Regex _nameExpression = new Regex("\\p{_xmlI}[\\p{_xmlC}-[:]]*", RegexOptions.None);

	public string Source => _xpathExpr;

	public TokenKind Kind => _kind;

	public int TokenStart => _tokenStart;

	public int TokenSize => _curIndex - _tokenStart;

	public int PrevTokenEnd => _prevTokenEnd;

	public string Name => _name;

	public string Prefix => _prefix;

	public string RawValue
	{
		get
		{
			if (_kind == TokenKind.Eof)
			{
				return TokenKindToString(_kind);
			}
			return _xpathExpr.Substring(_tokenStart, _curIndex - _tokenStart);
		}
	}

	public string StringValue => _stringValue;

	public bool CanBeFunction => _canBeFunction;

	public XPathAxis Axis => _axis;

	public XPathScanner(string xpathExpr)
		: this(xpathExpr, 0)
	{
	}

	public XPathScanner(string xpathExpr, int startFrom)
	{
		_xpathExpr = xpathExpr;
		_kind = TokenKind.Unknown;
		SetSourceIndex(startFrom);
		NextToken();
	}

	private void SetSourceIndex(int index)
	{
		_curIndex = index - 1;
		NextChar();
	}

	private void NextChar()
	{
		_curIndex++;
		if (_curIndex < _xpathExpr.Length)
		{
			_curChar = _xpathExpr[_curIndex];
		}
		else
		{
			_curChar = '\0';
		}
	}

	private void SkipSpace()
	{
		while (IsWhiteSpace(_curChar))
		{
			NextChar();
		}
	}

	private static bool IsAsciiDigit(char ch)
	{
		return (uint)(ch - 48) <= 9u;
	}

	public static bool IsWhiteSpace(char ch)
	{
		if (ch <= ' ')
		{
			if (ch != ' ' && ch != '\t' && ch != '\n')
			{
				return ch == '\r';
			}
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public void NextToken()
	{
		_prevTokenEnd = _curIndex;
		_prevKind = _kind;
		SkipSpace();
		_tokenStart = _curIndex;
		switch (_curChar)
		{
		case '\0':
			_kind = TokenKind.Eof;
			return;
		case '$':
		case '(':
		case ')':
		case ',':
		case '@':
		case '[':
		case ']':
		case '}':
			_kind = (TokenKind)_curChar;
			NextChar();
			return;
		case '.':
			NextChar();
			if (_curChar == '.')
			{
				_kind = TokenKind.DotDot;
				NextChar();
				return;
			}
			if (IsAsciiDigit(_curChar))
			{
				SetSourceIndex(_tokenStart);
				goto case '0';
			}
			_kind = TokenKind.Dot;
			return;
		case ':':
			NextChar();
			if (_curChar == ':')
			{
				_kind = TokenKind.ColonColon;
				NextChar();
			}
			else
			{
				_kind = TokenKind.Unknown;
			}
			return;
		case '*':
			_kind = TokenKind.Star;
			NextChar();
			CheckOperator(star: true);
			return;
		case '/':
			NextChar();
			if (_curChar == '/')
			{
				_kind = TokenKind.SlashSlash;
				NextChar();
			}
			else
			{
				_kind = TokenKind.Slash;
			}
			return;
		case '|':
			_kind = TokenKind.Union;
			NextChar();
			return;
		case '+':
			_kind = TokenKind.Plus;
			NextChar();
			return;
		case '-':
			_kind = TokenKind.Minus;
			NextChar();
			return;
		case '=':
			_kind = TokenKind.Eq;
			NextChar();
			return;
		case '!':
			NextChar();
			if (_curChar == '=')
			{
				_kind = TokenKind.Ne;
				NextChar();
			}
			else
			{
				_kind = TokenKind.Unknown;
			}
			return;
		case '<':
			NextChar();
			if (_curChar == '=')
			{
				_kind = TokenKind.Le;
				NextChar();
			}
			else
			{
				_kind = TokenKind.Lt;
			}
			return;
		case '>':
			NextChar();
			if (_curChar == '=')
			{
				_kind = TokenKind.Ge;
				NextChar();
			}
			else
			{
				_kind = TokenKind.Gt;
			}
			return;
		case '"':
		case '\'':
			_kind = TokenKind.String;
			ScanString();
			return;
		case '0':
		case '1':
		case '2':
		case '3':
		case '4':
		case '5':
		case '6':
		case '7':
		case '8':
		case '9':
			_kind = TokenKind.Number;
			ScanNumber();
			return;
		}
		_name = ScanNCName();
		if (_name != null)
		{
			_kind = TokenKind.Name;
			_prefix = string.Empty;
			_canBeFunction = false;
			_axis = XPathAxis.Unknown;
			bool flag = false;
			int curIndex = _curIndex;
			if (_curChar == ':')
			{
				NextChar();
				if (_curChar == ':')
				{
					NextChar();
					flag = true;
					SetSourceIndex(curIndex);
				}
				else
				{
					string text = ScanNCName();
					if (text != null)
					{
						_prefix = _name;
						_name = text;
						curIndex = _curIndex;
						SkipSpace();
						_canBeFunction = _curChar == '(';
						SetSourceIndex(curIndex);
					}
					else if (_curChar == '*')
					{
						NextChar();
						_prefix = _name;
						_name = "*";
					}
					else
					{
						SetSourceIndex(curIndex);
					}
				}
			}
			else
			{
				SkipSpace();
				if (_curChar == ':')
				{
					NextChar();
					if (_curChar == ':')
					{
						NextChar();
						flag = true;
					}
					SetSourceIndex(curIndex);
				}
				else
				{
					_canBeFunction = _curChar == '(';
				}
			}
			if (!CheckOperator(star: false) && flag)
			{
				_axis = CheckAxis();
			}
		}
		else
		{
			_kind = TokenKind.Unknown;
			NextChar();
		}
	}

	private bool CheckOperator(bool star)
	{
		TokenKind kind;
		if (star)
		{
			kind = TokenKind.Multiply;
		}
		else
		{
			if (_prefix.Length != 0 || _name.Length > 3)
			{
				return false;
			}
			switch (_name)
			{
			case "or":
				kind = TokenKind.Or;
				break;
			case "and":
				kind = TokenKind.And;
				break;
			case "div":
				kind = TokenKind.Divide;
				break;
			case "mod":
				kind = TokenKind.Modulo;
				break;
			default:
				return false;
			}
		}
		if (_prevKind <= TokenKind.Union)
		{
			return false;
		}
		switch (_prevKind)
		{
		case TokenKind.ColonColon:
		case TokenKind.SlashSlash:
		case TokenKind.Dollar:
		case TokenKind.LParens:
		case TokenKind.Comma:
		case TokenKind.Slash:
		case TokenKind.At:
		case TokenKind.LBracket:
			return false;
		default:
			_kind = kind;
			return true;
		}
	}

	private XPathAxis CheckAxis()
	{
		_kind = TokenKind.Axis;
		switch (_name)
		{
		case "ancestor":
			return XPathAxis.Ancestor;
		case "ancestor-or-self":
			return XPathAxis.AncestorOrSelf;
		case "attribute":
			return XPathAxis.Attribute;
		case "child":
			return XPathAxis.Child;
		case "descendant":
			return XPathAxis.Descendant;
		case "descendant-or-self":
			return XPathAxis.DescendantOrSelf;
		case "following":
			return XPathAxis.Following;
		case "following-sibling":
			return XPathAxis.FollowingSibling;
		case "namespace":
			return XPathAxis.Namespace;
		case "parent":
			return XPathAxis.Parent;
		case "preceding":
			return XPathAxis.Preceding;
		case "preceding-sibling":
			return XPathAxis.PrecedingSibling;
		case "self":
			return XPathAxis.Self;
		default:
			_kind = TokenKind.Name;
			return XPathAxis.Unknown;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	private void ScanNumber()
	{
		while (IsAsciiDigit(_curChar))
		{
			NextChar();
		}
		if (_curChar == '.')
		{
			NextChar();
			while (IsAsciiDigit(_curChar))
			{
				NextChar();
			}
		}
		if ((_curChar & -33) == 69)
		{
			NextChar();
			if (_curChar == '+' || _curChar == '-')
			{
				NextChar();
			}
			while (IsAsciiDigit(_curChar))
			{
				NextChar();
			}
			throw ScientificNotationException();
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	private void ScanString()
	{
		int num = _curIndex + 1;
		int num2 = _xpathExpr.IndexOf(_curChar, num);
		if (num2 < 0)
		{
			SetSourceIndex(_xpathExpr.Length);
			throw UnclosedStringException();
		}
		_stringValue = _xpathExpr.Substring(num, num2 - num);
		SetSourceIndex(num2 + 1);
	}

	private string ScanNCName()
	{
		Match match = _nameExpression.Match(_xpathExpr, _curIndex);
		if (match.Success)
		{
			_curIndex += match.Length - 1;
			NextChar();
			return match.Value;
		}
		return null;
	}

	public void PassToken(TokenKind t)
	{
		CheckToken(t);
		NextToken();
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public void CheckToken(TokenKind t)
	{
		if (_kind != t)
		{
			if (t == TokenKind.Eof)
			{
				throw EofExpectedException(RawValue);
			}
			throw TokenExpectedException(TokenKindToString(t), RawValue);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private string TokenKindToString(TokenKind t)
	{
		if (TokenKind.Eof < t)
		{
			return new string((char)t, 1);
		}
		return t switch
		{
			TokenKind.Name => "<_name>", 
			TokenKind.String => "<string literal>", 
			TokenKind.Eof => "<eof>", 
			_ => string.Empty, 
		};
	}

	public XPathParserException UnexpectedTokenException(string token)
	{
		return new XPathParserException(_xpathExpr, _tokenStart, _curIndex, string.Format(CultureInfo.InvariantCulture, "Unexpected token '{0}' in the expression.", new object[1] { token }));
	}

	public XPathParserException NodeTestExpectedException(string token)
	{
		return new XPathParserException(_xpathExpr, _tokenStart, _curIndex, string.Format(CultureInfo.InvariantCulture, "Expected a node test, found '{0}'.", new object[1] { token }));
	}

	public XPathParserException PredicateAfterDotException()
	{
		return new XPathParserException(_xpathExpr, _tokenStart, _curIndex, "Abbreviated step '.' cannot be followed by a predicate. Use the full form 'self::node()[predicate]' instead.");
	}

	public XPathParserException PredicateAfterDotDotException()
	{
		return new XPathParserException(_xpathExpr, _tokenStart, _curIndex, "Abbreviated step '..' cannot be followed by a predicate. Use the full form 'parent::node()[predicate]' instead.");
	}

	public XPathParserException ScientificNotationException()
	{
		return new XPathParserException(_xpathExpr, _tokenStart, _curIndex, "Scientific notation is not allowed.");
	}

	public XPathParserException UnclosedStringException()
	{
		return new XPathParserException(_xpathExpr, _tokenStart, _curIndex, "String literal was not closed.");
	}

	public XPathParserException EofExpectedException(string token)
	{
		return new XPathParserException(_xpathExpr, _tokenStart, _curIndex, string.Format(CultureInfo.InvariantCulture, "Expected end of the expression, found '{0}'.", new object[1] { token }));
	}

	public XPathParserException TokenExpectedException(string expectedToken, string actualToken)
	{
		return new XPathParserException(_xpathExpr, _tokenStart, _curIndex, string.Format(CultureInfo.InvariantCulture, "Expected token '{0}', found '{1}'.", new object[2] { expectedToken, actualToken }));
	}
}

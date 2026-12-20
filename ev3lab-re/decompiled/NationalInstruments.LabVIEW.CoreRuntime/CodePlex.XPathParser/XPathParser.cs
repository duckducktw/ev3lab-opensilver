using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Xml.XPath;

namespace CodePlex.XPathParser;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class XPathParser<Node>
{
	private XPathScanner _scanner;

	private IXPathBuilder<Node> _builder;

	private Stack<int> _posInfo = new Stack<int>();

	private static int[] _xPathOperatorPrecedence = new int[16]
	{
		0, 1, 2, 3, 3, 4, 4, 4, 4, 5,
		5, 6, 6, 6, 7, 8
	};

	public Node Parse(string xpathExpr, IXPathBuilder<Node> builder)
	{
		Node result = default;
		_scanner = new XPathScanner(xpathExpr);
		_builder = builder;
		_posInfo.Clear();
		try
		{
			_builder.StartBuild();
			result = ParseExpr();
			_scanner.CheckToken(TokenKind.Eof);
		}
		catch (XPathParserException ex)
		{
			if (ex.QueryString == null)
			{
				ex.QueryString = _scanner.Source;
				PopPosInfo(out var startChar, out var endChar);
				ex.StartChar = startChar;
				ex.EndChar = endChar;
			}
			throw;
		}
		finally
		{
			result = _builder.EndBuild(result);
		}
		return result;
	}

	private static bool IsStep(TokenKind tokenKind)
	{
		if (tokenKind != TokenKind.Dot && tokenKind != TokenKind.DotDot && tokenKind != TokenKind.At && tokenKind != TokenKind.Axis && tokenKind != TokenKind.Star)
		{
			return tokenKind == TokenKind.Name;
		}
		return true;
	}

	private Node ParseLocationPath()
	{
		if (_scanner.Kind == TokenKind.Slash)
		{
			_scanner.NextToken();
			Node val = _builder.Axis(XPathAxis.Root, XPathNodeType.All, null, null);
			if (IsStep(_scanner.Kind))
			{
				val = _builder.JoinStep(val, ParseRelativeLocationPath());
			}
			return val;
		}
		if (_scanner.Kind == TokenKind.SlashSlash)
		{
			_scanner.NextToken();
			return _builder.JoinStep(_builder.Axis(XPathAxis.Root, XPathNodeType.All, null, null), _builder.JoinStep(_builder.Axis(XPathAxis.DescendantOrSelf, XPathNodeType.All, null, null), ParseRelativeLocationPath()));
		}
		return ParseRelativeLocationPath();
	}

	private Node ParseRelativeLocationPath()
	{
		Node val = ParseStep();
		if (_scanner.Kind == TokenKind.Slash)
		{
			_scanner.NextToken();
			val = _builder.JoinStep(val, ParseRelativeLocationPath());
		}
		else if (_scanner.Kind == TokenKind.SlashSlash)
		{
			_scanner.NextToken();
			val = _builder.JoinStep(val, _builder.JoinStep(_builder.Axis(XPathAxis.DescendantOrSelf, XPathNodeType.All, null, null), ParseRelativeLocationPath()));
		}
		return val;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	private Node ParseStep()
	{
		Node val;
		if (TokenKind.Dot == _scanner.Kind)
		{
			_scanner.NextToken();
			val = _builder.Axis(XPathAxis.Self, XPathNodeType.All, null, null);
			if (TokenKind.LBracket == _scanner.Kind)
			{
				throw _scanner.PredicateAfterDotException();
			}
		}
		else if (TokenKind.DotDot == _scanner.Kind)
		{
			_scanner.NextToken();
			val = _builder.Axis(XPathAxis.Parent, XPathNodeType.All, null, null);
			if (TokenKind.LBracket == _scanner.Kind)
			{
				throw _scanner.PredicateAfterDotDotException();
			}
		}
		else
		{
			XPathAxis axis;
			switch (_scanner.Kind)
			{
			case TokenKind.Axis:
				axis = _scanner.Axis;
				_scanner.NextToken();
				_scanner.NextToken();
				break;
			case TokenKind.At:
				axis = XPathAxis.Attribute;
				_scanner.NextToken();
				break;
			case TokenKind.Name:
			case TokenKind.Star:
				axis = XPathAxis.Child;
				break;
			default:
				throw _scanner.UnexpectedTokenException(_scanner.RawValue);
			}
			val = ParseNodeTest(axis);
			while (TokenKind.LBracket == _scanner.Kind)
			{
				val = _builder.Predicate(val, ParsePredicate(), IsReverseAxis(axis));
			}
		}
		return val;
	}

	private static bool IsReverseAxis(XPathAxis axis)
	{
		if (axis != XPathAxis.Ancestor && axis != XPathAxis.Preceding && axis != XPathAxis.AncestorOrSelf)
		{
			return axis == XPathAxis.PrecedingSibling;
		}
		return true;
	}

	private Node ParseNodeTest(XPathAxis axis)
	{
		int tokenStart = _scanner.TokenStart;
		InternalParseNodeTest(_scanner, axis, out var nodeType, out var nodePrefix, out var nodeName);
		PushPosInfo(tokenStart, _scanner.PrevTokenEnd);
		Node result = _builder.Axis(axis, nodeType, nodePrefix, nodeName);
		PopPosInfo();
		return result;
	}

	private static bool IsNodeType(XPathScanner _scanner)
	{
		if (_scanner.Prefix.Length == 0)
		{
			if (!(_scanner.Name == "node") && !(_scanner.Name == "text") && !(_scanner.Name == "processing-instruction"))
			{
				return _scanner.Name == "comment";
			}
			return true;
		}
		return false;
	}

	private static XPathNodeType PrincipalNodeType(XPathAxis axis)
	{
		return axis switch
		{
			XPathAxis.Namespace => XPathNodeType.Namespace, 
			XPathAxis.Attribute => XPathNodeType.Attribute, 
			_ => XPathNodeType.Element, 
		};
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	private static void InternalParseNodeTest(XPathScanner _scanner, XPathAxis axis, out XPathNodeType nodeType, out string nodePrefix, out string nodeName)
	{
		switch (_scanner.Kind)
		{
		case TokenKind.Name:
			if (_scanner.CanBeFunction && IsNodeType(_scanner))
			{
				nodePrefix = null;
				nodeName = null;
				switch (_scanner.Name)
				{
				case "comment":
					nodeType = XPathNodeType.Comment;
					break;
				case "text":
					nodeType = XPathNodeType.Text;
					break;
				case "node":
					nodeType = XPathNodeType.All;
					break;
				default:
					nodeType = XPathNodeType.ProcessingInstruction;
					break;
				}
				_scanner.NextToken();
				_scanner.PassToken(TokenKind.LParens);
				if (nodeType == XPathNodeType.ProcessingInstruction && _scanner.Kind != TokenKind.RParens)
				{
					_scanner.CheckToken(TokenKind.String);
					nodePrefix = string.Empty;
					nodeName = _scanner.StringValue;
					_scanner.NextToken();
				}
				_scanner.PassToken(TokenKind.RParens);
			}
			else
			{
				nodePrefix = _scanner.Prefix;
				nodeName = _scanner.Name;
				nodeType = PrincipalNodeType(axis);
				_scanner.NextToken();
				if (nodeName == "*")
				{
					nodeName = null;
				}
			}
			break;
		case TokenKind.Star:
			nodePrefix = null;
			nodeName = null;
			nodeType = PrincipalNodeType(axis);
			_scanner.NextToken();
			break;
		default:
			throw _scanner.NodeTestExpectedException(_scanner.RawValue);
		}
	}

	private Node ParsePredicate()
	{
		_scanner.PassToken(TokenKind.LBracket);
		Node result = ParseExpr();
		_scanner.PassToken(TokenKind.RBracket);
		return result;
	}

	private Node ParseExpr()
	{
		return ParseSubExpr(0);
	}

	private Node ParseSubExpr(int callerPrec)
	{
		Node val;
		if (_scanner.Kind == TokenKind.Minus)
		{
			XPathOperator xPathOperator = XPathOperator.UnaryMinus;
			int callerPrec2 = _xPathOperatorPrecedence[(int)xPathOperator];
			_scanner.NextToken();
			val = _builder.Operator(xPathOperator, ParseSubExpr(callerPrec2), default);
		}
		else
		{
			val = ParseUnionExpr();
		}
		while (true)
		{
			XPathOperator xPathOperator = (XPathOperator)((_scanner.Kind <= TokenKind.Union) ? _scanner.Kind : TokenKind.Unknown);
			int num = _xPathOperatorPrecedence[(int)xPathOperator];
			if (num <= callerPrec)
			{
				break;
			}
			_scanner.NextToken();
			val = _builder.Operator(xPathOperator, val, ParseSubExpr(num));
		}
		return val;
	}

	private Node ParseUnionExpr()
	{
		int tokenStart = _scanner.TokenStart;
		Node val = ParsePathExpr();
		if (_scanner.Kind == TokenKind.Union)
		{
			PushPosInfo(tokenStart, _scanner.PrevTokenEnd);
			val = _builder.Operator(XPathOperator.Union, default, val);
			PopPosInfo();
			while (_scanner.Kind == TokenKind.Union)
			{
				_scanner.NextToken();
				tokenStart = _scanner.TokenStart;
				Node right = ParsePathExpr();
				PushPosInfo(tokenStart, _scanner.PrevTokenEnd);
				val = _builder.Operator(XPathOperator.Union, val, right);
				PopPosInfo();
			}
		}
		return val;
	}

	private Node ParsePathExpr()
	{
		if (IsPrimaryExpr())
		{
			int tokenStart = _scanner.TokenStart;
			Node val = ParseFilterExpr();
			int prevTokenEnd = _scanner.PrevTokenEnd;
			if (_scanner.Kind == TokenKind.Slash)
			{
				_scanner.NextToken();
				PushPosInfo(tokenStart, prevTokenEnd);
				val = _builder.JoinStep(val, ParseRelativeLocationPath());
				PopPosInfo();
			}
			else if (_scanner.Kind == TokenKind.SlashSlash)
			{
				_scanner.NextToken();
				PushPosInfo(tokenStart, prevTokenEnd);
				val = _builder.JoinStep(val, _builder.JoinStep(_builder.Axis(XPathAxis.DescendantOrSelf, XPathNodeType.All, null, null), ParseRelativeLocationPath()));
				PopPosInfo();
			}
			return val;
		}
		return ParseLocationPath();
	}

	private Node ParseFilterExpr()
	{
		int tokenStart = _scanner.TokenStart;
		Node val = ParsePrimaryExpr();
		int prevTokenEnd = _scanner.PrevTokenEnd;
		while (_scanner.Kind == TokenKind.LBracket)
		{
			PushPosInfo(tokenStart, prevTokenEnd);
			val = _builder.Predicate(val, ParsePredicate(), reverseStep: false);
			PopPosInfo();
		}
		return val;
	}

	private bool IsPrimaryExpr()
	{
		if (_scanner.Kind != TokenKind.String && _scanner.Kind != TokenKind.Number && _scanner.Kind != TokenKind.Dollar && _scanner.Kind != TokenKind.LParens)
		{
			if (_scanner.Kind == TokenKind.Name && _scanner.CanBeFunction)
			{
				return !IsNodeType(_scanner);
			}
			return false;
		}
		return true;
	}

	private Node ParsePrimaryExpr()
	{
		Node result;
		switch (_scanner.Kind)
		{
		case TokenKind.String:
			result = _builder.String(_scanner.StringValue);
			_scanner.NextToken();
			break;
		case TokenKind.Number:
			result = _builder.Number(_scanner.RawValue);
			_scanner.NextToken();
			break;
		case TokenKind.Dollar:
		{
			int tokenStart = _scanner.TokenStart;
			_scanner.NextToken();
			_scanner.CheckToken(TokenKind.Name);
			PushPosInfo(tokenStart, _scanner.TokenStart + _scanner.TokenSize);
			result = _builder.Variable(_scanner.Prefix, _scanner.Name);
			PopPosInfo();
			_scanner.NextToken();
			break;
		}
		case TokenKind.LParens:
			_scanner.NextToken();
			result = ParseExpr();
			_scanner.PassToken(TokenKind.RParens);
			break;
		default:
			result = ParseFunctionCall();
			break;
		}
		return result;
	}

	private Node ParseFunctionCall()
	{
		List<Node> list = new List<Node>();
		string name = _scanner.Name;
		string prefix = _scanner.Prefix;
		int tokenStart = _scanner.TokenStart;
		_scanner.PassToken(TokenKind.Name);
		_scanner.PassToken(TokenKind.LParens);
		if (_scanner.Kind != TokenKind.RParens)
		{
			while (true)
			{
				list.Add(ParseExpr());
				if (_scanner.Kind != TokenKind.Comma)
				{
					break;
				}
				_scanner.NextToken();
			}
			_scanner.CheckToken(TokenKind.RParens);
		}
		_scanner.NextToken();
		PushPosInfo(tokenStart, _scanner.PrevTokenEnd);
		Node result = _builder.Function(prefix, name, list);
		PopPosInfo();
		return result;
	}

	private void PushPosInfo(int startChar, int endChar)
	{
		_posInfo.Push(startChar);
		_posInfo.Push(endChar);
	}

	private void PopPosInfo()
	{
		_posInfo.Pop();
		_posInfo.Pop();
	}

	private void PopPosInfo(out int startChar, out int endChar)
	{
		endChar = _posInfo.Pop();
		startChar = _posInfo.Pop();
	}

	private static double ToDouble(string str)
	{
		if (double.TryParse(str, NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, NumberFormatInfo.InvariantInfo, out var result))
		{
			return result;
		}
		return double.NaN;
	}
}

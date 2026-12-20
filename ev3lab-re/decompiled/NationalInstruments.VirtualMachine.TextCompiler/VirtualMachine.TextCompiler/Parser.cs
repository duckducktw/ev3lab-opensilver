using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace VirtualMachine.TextCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public class Parser
{
	private Queue<Token> _tokens = new Queue<Token>();

	private Token _currentToken;

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Can't use LabVIEW for this yet.")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "Can't use LabVIEW for this yet.")]
	public Dictionary<string, int> FunctionDefinitions { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Can't use LabVIEW for this yet.")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "Can't use LabVIEW for this yet.")]
	public List<string> HiPrecedenceUnOps { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Can't use LabVIEW for this yet.")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "Can't use LabVIEW for this yet.")]
	public List<string> HiPrecedenceBinOps { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Can't use LabVIEW for this yet.")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "Can't use LabVIEW for this yet.")]
	public List<string> LowPrecedenceBinOps { get; set; }

	public int ErrorPosition { get; set; }

	public string ErrorMessage { get; set; }

	public Parser()
	{
		FunctionDefinitions = new Dictionary<string, int>();
		FunctionDefinitions.Add("min", -1);
		FunctionDefinitions.Add("max", -1);
		FunctionDefinitions.Add("sin", 1);
		FunctionDefinitions.Add("cos", 1);
		FunctionDefinitions.Add("tan", 1);
		FunctionDefinitions.Add("asin", 1);
		FunctionDefinitions.Add("acos", 1);
		FunctionDefinitions.Add("atan", 1);
		FunctionDefinitions.Add("log", 1);
		FunctionDefinitions.Add("ln", 1);
		FunctionDefinitions.Add("abs", 1);
		FunctionDefinitions.Add("sign", 1);
		FunctionDefinitions.Add("sqrt", 1);
		FunctionDefinitions.Add("floor", 1);
		FunctionDefinitions.Add("ceil", 1);
		FunctionDefinitions.Add("round", 1);
		FunctionDefinitions.Add("div", 2);
		FunctionDefinitions.Add("mod", 2);
		HiPrecedenceUnOps = new List<string> { "-" };
		HiPrecedenceBinOps = new List<string> { "*", "/", "^", "%" };
		LowPrecedenceBinOps = new List<string> { "+", "-" };
	}

	public AstNode BuildAst(string expression)
	{
		_tokens.Clear();
		AstNode result = null;
		ErrorPosition = -1;
		ErrorMessage = string.Empty;
		try
		{
			Tokenize(expression);
			Consume();
			result = ParseExpression();
			if (_currentToken.TokenType != TokenType.End)
			{
				ErrorPosition = _currentToken.Start;
				ErrorMessage = "E4:Extra characters.";
			}
		}
		catch (ArgumentException ex)
		{
			ErrorMessage = ex.Message;
		}
		return result;
	}

	private AstNode ParseFactor()
	{
		AstNode astNode = null;
		if (HiPrecedenceUnOps.Contains(_currentToken.Value))
		{
			Token currentToken = _currentToken;
			Consume();
			astNode = ParseFactor();
			astNode = new AstNode(currentToken, astNode);
		}
		else if (FunctionDefinitions.ContainsKey(_currentToken.Value))
		{
			int num = FunctionDefinitions[_currentToken.Value];
			int num2 = 0;
			Token currentToken2 = _currentToken;
			currentToken2.TokenType = TokenType.Op;
			Consume();
			Consume("(");
			astNode = new AstNode(currentToken2);
			while (_currentToken.Value != ")")
			{
				AstNode item = ParseExpression();
				astNode.Children.Add(item);
				num2++;
				if (_currentToken.TokenType != TokenType.Separator)
				{
					break;
				}
				Consume();
			}
			Consume(")");
			if (num == -1 && num2 == 0)
			{
				astNode.Op.TokenType = TokenType.Bogus;
			}
			else if (num != -1 && num != num2)
			{
				astNode.Op.TokenType = TokenType.Bogus;
			}
		}
		else if (_currentToken.TokenType == TokenType.Name)
		{
			astNode = new AstNode(_currentToken);
			Consume();
		}
		else if (_currentToken.TokenType == TokenType.Number)
		{
			astNode = new AstNode(_currentToken);
			Consume();
		}
		else
		{
			if (!(_currentToken.Value == "("))
			{
				ErrorPosition = _currentToken.Start;
				throw new ArgumentException("E3:Unexpected end of expression.");
			}
			Consume();
			astNode = ParseExpression();
			Consume(")");
		}
		return astNode;
	}

	private AstNode ParseTerm()
	{
		AstNode astNode = ParseFactor();
		while (HiPrecedenceBinOps.Contains(_currentToken.Value))
		{
			Token currentToken = _currentToken;
			Consume();
			AstNode input = ParseFactor();
			astNode = new AstNode(currentToken, astNode, input);
		}
		return astNode;
	}

	private AstNode ParseExpression()
	{
		AstNode astNode = ParseTerm();
		while (LowPrecedenceBinOps.Contains(_currentToken.Value))
		{
			Token currentToken = _currentToken;
			Consume();
			AstNode input = ParseTerm();
			astNode = new AstNode(currentToken, astNode, input);
		}
		return astNode;
	}

	private void Consume()
	{
		_currentToken = _tokens.Dequeue();
	}

	private void Consume(string value)
	{
		if (value == _currentToken.Value)
		{
			Consume();
			return;
		}
		ErrorPosition = _currentToken.Start;
		throw new ArgumentException("E2:Expected \"" + value + "\".");
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "c", Justification = "TODO")]
	public TokenType GetCharType(char c)
	{
		switch (c)
		{
		case ' ':
			return TokenType.Space;
		default:
			if (c != '.' && c != ',')
			{
				if (!char.IsLetter(c))
				{
					switch (c)
					{
					case '_':
						break;
					case '%':
					case '(':
					case ')':
					case '*':
					case '+':
					case '-':
					case '/':
					case '^':
						return TokenType.Op;
					case ';':
						return TokenType.Separator;
					default:
						return TokenType.Bogus;
					}
				}
				return TokenType.Name;
			}
			goto case '0';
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
			return TokenType.Number;
		}
	}

	[SuppressMessage("Microsoft.Globalization", "CA1304:SpecifyCultureInfo", MessageId = "System.String.ToLower", Justification = "TODO")]
	public void Tokenize(string expression)
	{
		char[] array = (expression + " ").ToCharArray();
		int num = 0;
		string empty = string.Empty;
		int i = 0;
		while (i < array.Length)
		{
			TokenType charType = GetCharType(array[i]);
			switch (charType)
			{
			case TokenType.Space:
				for (; i < array.Length && GetCharType(array[i]) == TokenType.Space; i++)
				{
				}
				break;
			case TokenType.Name:
				num = i++;
				for (; i < array.Length && (GetCharType(array[i]) == TokenType.Name || GetCharType(array[i]) == TokenType.Number); i++)
				{
				}
				empty = new string(array, num, i - num);
				_tokens.Enqueue(new Token
				{
					Value = empty,
					TokenType = TokenType.Name,
					Start = num,
					End = i - 1
				});
				break;
			case TokenType.Number:
				num = i++;
				for (; i < array.Length && GetCharType(array[i]) == TokenType.Number; i++)
				{
				}
				empty = new string(array, num, i - num);
				_tokens.Enqueue(new Token
				{
					Value = empty,
					TokenType = TokenType.Number,
					Start = num,
					End = i - 1
				});
				break;
			case TokenType.Op:
			case TokenType.Separator:
				num = i++;
				empty = new string(array, num, 1);
				_tokens.Enqueue(new Token
				{
					Value = empty,
					TokenType = charType,
					Start = num,
					End = i - 1
				});
				break;
			default:
				ErrorPosition = i;
				throw new ArgumentException("E1:Illegal character \"" + array[i] + "\".");
			}
		}
		_tokens.Enqueue(new Token
		{
			Value = "END",
			TokenType = TokenType.End,
			Start = expression.Length
		});
	}
}

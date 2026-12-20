using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class LocationPathParser
{
	private enum LocationPathTokenType
	{
		None,
		Slash,
		DoubleColon,
		Equals,
		At,
		LeftBracket,
		RightBracket,
		Dot,
		DoubleDot,
		Star,
		Child,
		Descendant,
		DescendantOrSelf,
		Parent,
		Ancestor,
		AncestorOrSelf,
		Self,
		Name,
		StringLiteral,
		IntLiteral,
		BoolLiteral,
		And,
		Or
	}

	private enum ParserState
	{
		Init,
		BeginInitStep,
		BeginStep,
		ReadElementTest,
		ExpectDoubleColon,
		TryReadPredicates,
		BeginPredicate,
		EndPredicate,
		EndStep,
		Done
	}

	private struct LocationPathToken
	{
		public LocationPathTokenType Type { get; set; }

		public object Value { get; set; }
	}

	private class LocationPathTokenizer
	{
		private string _str;

		private int _index;

		internal LocationPathTokenizer(string input)
		{
			_str = input;
			_index = 0;
		}

		[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
		internal LocationPathToken GetNextToken()
		{
			LocationPathToken result = default;
			while (_index < _str.Length && char.IsWhiteSpace(_str[_index]))
			{
				_index++;
			}
			if (_index >= _str.Length)
			{
				result.Type = LocationPathTokenType.None;
				return result;
			}
			switch (_str[_index])
			{
			case ':':
				if (_str[_index + 1] == ':')
				{
					result.Type = LocationPathTokenType.DoubleColon;
					_index += 2;
					break;
				}
				throw new InvalidOperationException("Expected double colon.");
			case '=':
				_index++;
				result.Type = LocationPathTokenType.Equals;
				break;
			case '@':
				_index++;
				result.Type = LocationPathTokenType.At;
				break;
			case '\'':
			{
				int startIndex = _index + 1;
				string value = _str.SubstringUntil(startIndex, (char ch) => ch == '\'', out _index);
				if (_str[_index] == '\'')
				{
					result.Type = LocationPathTokenType.StringLiteral;
					result.Value = value;
					_index++;
					break;
				}
				throw new InvalidOperationException("Reached end of string; expected '.");
			}
			case '/':
				_index++;
				result.Type = LocationPathTokenType.Slash;
				break;
			case '[':
				_index++;
				result.Type = LocationPathTokenType.LeftBracket;
				break;
			case ']':
				_index++;
				result.Type = LocationPathTokenType.RightBracket;
				break;
			case '.':
				if (_index + 1 < _str.Length && _str[_index + 1] == '.')
				{
					_index += 2;
					result.Type = LocationPathTokenType.DoubleDot;
				}
				else
				{
					_index++;
					result.Type = LocationPathTokenType.Dot;
				}
				break;
			case '*':
				_index++;
				result.Type = LocationPathTokenType.Star;
				break;
			default:
				if (char.IsNumber(_str[_index]))
				{
					int index = _index;
					string s = _str.SubstringWhile(index, char.IsNumber, out _index);
					result.Value = int.Parse(s, CultureInfo.CurrentCulture);
					result.Type = LocationPathTokenType.IntLiteral;
				}
				else if (char.IsLetter(_str[_index]) || _str[_index] == '-')
				{
					int index2 = _index;
					string text = _str.SubstringWhile(index2, (char ch) => char.IsLetter(ch) || ch == '-', out _index);
					switch (text)
					{
					case "descendant-or-self":
						result.Type = LocationPathTokenType.DescendantOrSelf;
						break;
					case "ancestor-or-self":
						result.Type = LocationPathTokenType.AncestorOrSelf;
						break;
					case "ancestor":
						result.Type = LocationPathTokenType.Ancestor;
						break;
					case "descendant":
						result.Type = LocationPathTokenType.Descendant;
						break;
					case "child":
						result.Type = LocationPathTokenType.Child;
						break;
					case "parent":
						result.Type = LocationPathTokenType.Parent;
						break;
					case "self":
						result.Type = LocationPathTokenType.Self;
						break;
					case "true":
					case "True":
						result.Type = LocationPathTokenType.BoolLiteral;
						result.Value = true;
						break;
					case "false":
					case "False":
						result.Type = LocationPathTokenType.BoolLiteral;
						result.Value = false;
						break;
					case "and":
						result.Type = LocationPathTokenType.And;
						break;
					case "or":
						result.Type = LocationPathTokenType.Or;
						break;
					default:
						result.Type = LocationPathTokenType.Name;
						result.Value = text;
						break;
					}
				}
				else
				{
					result.Type = LocationPathTokenType.None;
					_index++;
				}
				break;
			}
			return result;
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public static DPath ParseLocationPath(string str)
	{
		ParserState parserState = ParserState.Init;
		LocationPathToken locationPathToken = default;
		LocationPathTokenizer locationPathTokenizer = new LocationPathTokenizer(str);
		Stack<DPathStep> stack = new Stack<DPathStep>();
		DPathStep dPathStep = null;
		Stack<DPathPredicate> stack2 = new Stack<DPathPredicate>();
		DPathPredicate dPathPredicate = null;
		bool flag = false;
		bool flag2 = true;
		while (parserState != ParserState.Done)
		{
			if (flag2)
			{
				locationPathToken = locationPathTokenizer.GetNextToken();
			}
			switch (parserState)
			{
			case ParserState.Init:
			{
				LocationPathTokenType type5 = locationPathToken.Type;
				if (type5 == LocationPathTokenType.Slash)
				{
					flag = true;
					parserState = ParserState.BeginInitStep;
					flag2 = true;
				}
				else
				{
					parserState = ParserState.BeginInitStep;
					flag2 = false;
				}
				break;
			}
			case ParserState.BeginInitStep:
				dPathStep = new DPathStep();
				stack.Push(dPathStep);
				switch (locationPathToken.Type)
				{
				case LocationPathTokenType.Ancestor:
					dPathStep.Axis = DPathStepAxis.Ancestor;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				case LocationPathTokenType.AncestorOrSelf:
					dPathStep.Axis = DPathStepAxis.AncestorOrSelf;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				case LocationPathTokenType.Child:
					dPathStep.Axis = DPathStepAxis.Child;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				case LocationPathTokenType.Descendant:
					dPathStep.Axis = DPathStepAxis.Descendant;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				case LocationPathTokenType.DescendantOrSelf:
					dPathStep.Axis = DPathStepAxis.DescendantOrSelf;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				case LocationPathTokenType.Parent:
					dPathStep.Axis = DPathStepAxis.Parent;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				case LocationPathTokenType.Self:
					dPathStep.Axis = DPathStepAxis.Self;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				case LocationPathTokenType.Dot:
					dPathStep.Axis = DPathStepAxis.Self;
					dPathStep.TypeName = "Object";
					parserState = ParserState.TryReadPredicates;
					flag2 = true;
					break;
				case LocationPathTokenType.DoubleDot:
					dPathStep.Axis = DPathStepAxis.Parent;
					dPathStep.TypeName = "Object";
					parserState = ParserState.TryReadPredicates;
					flag2 = true;
					break;
				default:
					dPathStep.Axis = (flag ? DPathStepAxis.Self : DPathStepAxis.Child);
					parserState = ParserState.ReadElementTest;
					flag2 = false;
					break;
				}
				break;
			case ParserState.BeginStep:
				dPathStep = new DPathStep();
				stack.Push(dPathStep);
				switch (locationPathToken.Type)
				{
				case LocationPathTokenType.Ancestor:
					dPathStep.Axis = DPathStepAxis.Ancestor;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				case LocationPathTokenType.AncestorOrSelf:
					dPathStep.Axis = DPathStepAxis.AncestorOrSelf;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				case LocationPathTokenType.Child:
					dPathStep.Axis = DPathStepAxis.Child;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				case LocationPathTokenType.Descendant:
					dPathStep.Axis = DPathStepAxis.Descendant;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				case LocationPathTokenType.DescendantOrSelf:
					dPathStep.Axis = DPathStepAxis.DescendantOrSelf;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				case LocationPathTokenType.Parent:
					dPathStep.Axis = DPathStepAxis.Parent;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				case LocationPathTokenType.Self:
					dPathStep.Axis = DPathStepAxis.Self;
					parserState = ParserState.ExpectDoubleColon;
					flag2 = true;
					break;
				default:
					dPathStep.Axis = DPathStepAxis.Child;
					parserState = ParserState.ReadElementTest;
					flag2 = false;
					break;
				}
				break;
			case ParserState.ExpectDoubleColon:
				if (locationPathToken.Type == LocationPathTokenType.DoubleColon)
				{
					parserState = ParserState.ReadElementTest;
					flag2 = true;
					break;
				}
				throw new InvalidOperationException("Expected ::.");
			case ParserState.ReadElementTest:
				switch (locationPathToken.Type)
				{
				case LocationPathTokenType.Star:
					dPathStep.IsStrongType = false;
					dPathStep.TypeName = "Object";
					parserState = ParserState.TryReadPredicates;
					flag2 = true;
					break;
				case LocationPathTokenType.Equals:
					dPathStep.IsStrongType = false;
					locationPathToken = locationPathTokenizer.GetNextToken();
					if (locationPathToken.Type == LocationPathTokenType.Name)
					{
						dPathStep.TypeName = (string)locationPathToken.Value;
						parserState = ParserState.TryReadPredicates;
						flag2 = true;
						break;
					}
					throw new InvalidOperationException("Expected name.");
				case LocationPathTokenType.Name:
					dPathStep.TypeName = (string)locationPathToken.Value;
					dPathStep.IsStrongType = true;
					parserState = ParserState.TryReadPredicates;
					flag2 = true;
					break;
				default:
					throw new InvalidOperationException("Expected *, =, or name.");
				}
				break;
			case ParserState.TryReadPredicates:
			{
				LocationPathTokenType type4 = locationPathToken.Type;
				if (type4 == LocationPathTokenType.LeftBracket)
				{
					parserState = ParserState.BeginPredicate;
					flag2 = true;
				}
				else
				{
					parserState = ParserState.EndStep;
					flag2 = false;
				}
				break;
			}
			case ParserState.BeginPredicate:
			{
				dPathPredicate = new DPathPredicate();
				stack2.Push(dPathPredicate);
				LocationPathTokenType type = locationPathToken.Type;
				if (type == LocationPathTokenType.At)
				{
					locationPathToken = locationPathTokenizer.GetNextToken();
					LocationPathTokenType type2 = locationPathToken.Type;
					if (type2 == LocationPathTokenType.Name)
					{
						dPathPredicate.PropertyName = (string)locationPathToken.Value;
						LocationPathTokenType type3 = locationPathTokenizer.GetNextToken().Type;
						if (type3 == LocationPathTokenType.Equals)
						{
							locationPathToken = locationPathTokenizer.GetNextToken();
							switch (locationPathToken.Type)
							{
							case LocationPathTokenType.StringLiteral:
							case LocationPathTokenType.IntLiteral:
							case LocationPathTokenType.BoolLiteral:
								dPathPredicate.TestValue = locationPathToken.Value;
								parserState = ParserState.EndPredicate;
								flag2 = true;
								break;
							default:
								throw new InvalidOperationException("Expected property value.");
							}
							break;
						}
						throw new InvalidOperationException("Expected =.");
					}
					throw new InvalidOperationException("Expected property name.");
				}
				throw new InvalidOperationException("Expected @.");
			}
			case ParserState.EndPredicate:
				switch (locationPathToken.Type)
				{
				case LocationPathTokenType.RightBracket:
				{
					List<DPathPredicate> list = new List<DPathPredicate>();
					while (stack2.Count > 0)
					{
						list.Insert(0, stack2.Pop());
					}
					DPathConjunctivePredicate item = new DPathConjunctivePredicate(list);
					dPathStep.Predicates.Add(item);
					parserState = ParserState.EndStep;
					flag2 = true;
					break;
				}
				case LocationPathTokenType.And:
					parserState = ParserState.BeginPredicate;
					flag2 = true;
					break;
				case LocationPathTokenType.Or:
				{
					List<DPathPredicate> list = new List<DPathPredicate>();
					while (stack2.Count > 0)
					{
						list.Insert(0, stack2.Pop());
					}
					DPathConjunctivePredicate item = new DPathConjunctivePredicate(list);
					dPathStep.Predicates.Add(item);
					parserState = ParserState.BeginPredicate;
					flag2 = true;
					break;
				}
				default:
					throw new InvalidOperationException("Expected ], 'and', or 'or'.");
				}
				break;
			case ParserState.EndStep:
				switch (locationPathToken.Type)
				{
				case LocationPathTokenType.Slash:
					parserState = ParserState.BeginStep;
					flag2 = true;
					break;
				case LocationPathTokenType.None:
					parserState = ParserState.Done;
					flag2 = false;
					break;
				default:
					throw new InvalidOperationException("Expected / or EOF.");
				}
				break;
			}
		}
		DPath restOfPath = null;
		while (stack.Count > 1)
		{
			restOfPath = new DPath(isAbsolutePath: false, stack.Pop(), restOfPath);
		}
		return new DPath(flag, stack.Pop(), restOfPath);
	}
}

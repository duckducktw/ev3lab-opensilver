using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using NationalInstruments.LabVIEW.DFIR;
using VirtualMachine.TextCompiler;

namespace NationalInstruments.LabVIEW.DFIRVIModelTranslation;

public class AstToDFIR
{
	private Diagram _diagram;

	private List<BorderNode> _variables;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public AstToDFIR(Diagram currentDiagram, List<BorderNode> inputList)
	{
		_diagram = currentDiagram;
		_variables = inputList;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private Terminal StringToDFIRNodeMapper(string nodeType)
	{
		Node node;
		switch (nodeType)
		{
		case "+":
			node = AddPrimitive.Create(_diagram);
			break;
		case "negate":
			node = NegatePrimitive.Create(_diagram);
			break;
		case "-":
			node = SubtractPrimitive.Create(_diagram);
			break;
		case "*":
			node = MultiplyPrimitive.Create(_diagram);
			break;
		case "/":
			node = DividePrimitive.Create(_diagram);
			break;
		case "^":
			node = PowerOfXPrimitive.Create(_diagram);
			break;
		case "floor":
			node = RoundTowardMinusInfinityPrimitive.Create(_diagram);
			break;
		case "ceil":
			node = RoundTowardPlusInfinityPrimitive.Create(_diagram);
			break;
		case "round":
		case "rnd":
			node = RoundToNearestPrimitive.Create(_diagram);
			break;
		case "abs":
			node = AbsoluteValuePrimitive.Create(_diagram);
			break;
		case "sin":
		case "sine":
			node = SinePrimitive.Create(_diagram);
			break;
		case "cos":
		case "cosine":
			node = CosinePrimitive.Create(_diagram);
			break;
		case "tan":
		case "tangent":
			node = TangentPrimitive.Create(_diagram);
			break;
		case "asin":
			node = InverseSinePrimitive.Create(_diagram);
			break;
		case "acos":
			node = InverseCosinePrimitive.Create(_diagram);
			break;
		case "atan":
			node = InverseTangentPrimitive.Create(_diagram);
			break;
		case "sqrt":
			node = SquareRootPrimitive.Create(_diagram);
			break;
		case "log":
			node = LogarithmBase10Primitive.Create(_diagram);
			break;
		case "ln":
			node = NaturalLogarithmPrimitive.Create(_diagram);
			break;
		case "%":
			return QuotientAndRemainderPrimitive.Create(_diagram).RemainderTerminal;
		default:
			throw new NotImplementedException("Invalid operand: " + nodeType);
		}
		return node.Terminals.First((Terminal t) => Terminal.IsOutput(t));
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public Terminal BinaryToDFIR(AstNode expression)
	{
		Terminal terminal = ToDFIR(expression.Children[0]);
		Terminal terminal2 = ToDFIR(expression.Children[1]);
		Terminal terminal3 = null;
		terminal3 = StringToDFIRNodeMapper(expression.Op.Value);
		Node parentNode = terminal3.ParentNode;
		PropertyInfo property = parentNode.GetType().GetProperty("XTerminal");
		PropertyInfo property2 = parentNode.GetType().GetProperty("YTerminal");
		Terminal otherTerminal = (Terminal)property.GetValue(parentNode, null);
		Terminal otherTerminal2 = (Terminal)property2.GetValue(parentNode, null);
		terminal.WireTo(otherTerminal);
		terminal2.WireTo(otherTerminal2);
		return terminal3;
	}

	public Terminal LeafToDFIR(AstNode expression)
	{
		if (expression.Op.TokenType == TokenType.Number)
		{
			expression.Op.Value = expression.Op.Value.Replace(',', '.');
			Constant constant = Constant.Create(_diagram, float.Parse(expression.Op.Value, CultureInfo.InvariantCulture));
			return constant.OutputTerminal;
		}
		if (expression.Op.TokenType == TokenType.Name)
		{
			return expression.Op.Value.ToUpperInvariant() switch
			{
				"A" => _variables[0].GetInnerTerminal(0, 0), 
				"B" => _variables[1].GetInnerTerminal(0, 0), 
				"C" => _variables[2].GetInnerTerminal(0, 0), 
				"D" => _variables[3].GetInnerTerminal(0, 0), 
				_ => throw new NotImplementedException("Not a recognized variable: " + expression.Op.Value), 
			};
		}
		throw new NotImplementedException("Invalid expression, can't handle: " + expression.Op.Value);
	}

	public Terminal ToDFIR(AstNode expression)
	{
		if (expression.Children.Count == 2)
		{
			return BinaryToDFIR(expression);
		}
		if (expression.Children.Count == 1)
		{
			return UnaryToDFIR(expression);
		}
		return LeafToDFIR(expression);
	}

	private Terminal UnaryToDFIR(AstNode expression)
	{
		Terminal terminal = ToDFIR(expression.Children[0]);
		if (expression.Op.Value == "-")
		{
			expression.Op.Value = "negate";
		}
		Terminal terminal2 = StringToDFIRNodeMapper(expression.Op.Value);
		terminal.WireTo(terminal2.ParentNode.Terminals.First((Terminal t) => Terminal.IsInput(t)));
		return terminal2;
	}
}

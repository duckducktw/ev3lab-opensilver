using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Xml.Linq;
using CodePlex.XPathParser;

namespace NationalInstruments.LabVIEW.CoreRuntime.Internal.XPathEvaluator;

internal class XPathBinaryExpression : XPathExpression
{
	private XPathExpression _leftOperand;

	private XPathExpression _rightOperand;

	private XPathOperator _op;

	private XPathBinaryExpression()
	{
	}

	public XPathBinaryExpression(XPathExpression leftOperand, XPathOperator op, XPathExpression rightOperand)
	{
		_leftOperand = leftOperand;
		_rightOperand = rightOperand;
		_op = op;
	}

	private static bool IsOperationAllowedBetweenTypes(XPathResultType leftType, XPathResultType rightType, out XPathResultType operationType)
	{
		operationType = XPathResultType.Unknown;
		if (leftType == XPathResultType.Unknown || rightType == XPathResultType.Unknown)
		{
			return false;
		}
		if (leftType == XPathResultType.Boolean || rightType == XPathResultType.Boolean)
		{
			operationType = XPathResultType.Boolean;
			return true;
		}
		if (leftType == XPathResultType.Numeric || rightType == XPathResultType.Numeric)
		{
			operationType = XPathResultType.Numeric;
			return true;
		}
		if (leftType == XPathResultType.String || rightType == XPathResultType.String)
		{
			operationType = XPathResultType.String;
			return true;
		}
		operationType = XPathResultType.NodeSet;
		return true;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public override XPathResult Evaluate(XObject node)
	{
		XPathResult xPathResult = _rightOperand.Evaluate(node);
		XPathResult xPathResult2 = _leftOperand.Evaluate(node);
		if (!IsOperationAllowedBetweenTypes(xPathResult2.Type, xPathResult.Type, out var operationType))
		{
			throw new NotSupportedException("Operation between incompatible types not allowed");
		}
		if ((xPathResult2.Type == XPathResultType.NodeSet && xPathResult2.NodeSet.Count() == 0) || (xPathResult.Type == XPathResultType.NodeSet && xPathResult.NodeSet.Count() == 0))
		{
			return new XPathResult(result: false);
		}
		switch (_op)
		{
		case XPathOperator.And:
			if (operationType != XPathResultType.Boolean)
			{
				throw new NotSupportedException("And operation is supported only on booleans");
			}
			return new XPathResult((bool)xPathResult2 && (bool)xPathResult);
		case XPathOperator.Divide:
			if (operationType != XPathResultType.Numeric)
			{
				throw new NotSupportedException("Div operation is supported only on numerics");
			}
			return new XPathResult((double)xPathResult2 / (double)xPathResult);
		case XPathOperator.Eq:
			return new XPathResult(xPathResult2.Equals(xPathResult));
		case XPathOperator.Ge:
			if (operationType != XPathResultType.Numeric)
			{
				throw new NotSupportedException(">= operation is supported only on numerics");
			}
			return new XPathResult((double)xPathResult2 >= (double)xPathResult);
		case XPathOperator.Gt:
			if (operationType != XPathResultType.Numeric)
			{
				throw new NotSupportedException("> operation is supported only on numerics");
			}
			return new XPathResult((double)xPathResult2 > (double)xPathResult);
		case XPathOperator.Le:
			if (operationType != XPathResultType.Numeric)
			{
				throw new NotSupportedException("<= operation is supported only on numerics");
			}
			return new XPathResult((double)xPathResult2 <= (double)xPathResult);
		case XPathOperator.Lt:
			if (operationType != XPathResultType.Numeric)
			{
				throw new NotSupportedException("< operation is supported only on numerics");
			}
			return new XPathResult((double)xPathResult2 < (double)xPathResult);
		case XPathOperator.Minus:
			if (operationType != XPathResultType.Numeric)
			{
				throw new NotSupportedException("- operation is supported only on numerics");
			}
			return new XPathResult((double)xPathResult2 - (double)xPathResult);
		case XPathOperator.Modulo:
			if (operationType != XPathResultType.Numeric)
			{
				throw new NotSupportedException("mod operation is supported only on numerics");
			}
			return new XPathResult((double)xPathResult2 % (double)xPathResult);
		case XPathOperator.Multiply:
			if (operationType != XPathResultType.Numeric)
			{
				throw new NotSupportedException("* operation is supported only on numerics");
			}
			return new XPathResult((double)xPathResult2 * (double)xPathResult);
		case XPathOperator.Ne:
			return new XPathResult(!xPathResult2.Equals(xPathResult));
		case XPathOperator.Or:
			if (operationType != XPathResultType.Boolean)
			{
				throw new NotSupportedException("Or operation is supported only on booleans");
			}
			return new XPathResult((bool)xPathResult2 || (bool)xPathResult);
		case XPathOperator.Plus:
			if (operationType != XPathResultType.Numeric)
			{
				throw new NotSupportedException("+ operation is supported only on numerics");
			}
			return new XPathResult((double)xPathResult2 + (double)xPathResult);
		case XPathOperator.Union:
			return xPathResult2 | xPathResult;
		default:
			throw new NotSupportedException("Unknown binary operation");
		}
	}
}

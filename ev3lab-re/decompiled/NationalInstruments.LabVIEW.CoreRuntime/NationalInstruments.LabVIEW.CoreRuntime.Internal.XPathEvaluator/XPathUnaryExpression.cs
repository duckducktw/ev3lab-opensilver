using System;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Linq;
using CodePlex.XPathParser;

namespace NationalInstruments.LabVIEW.CoreRuntime.Internal.XPathEvaluator;

internal class XPathUnaryExpression : XPathExpression
{
	private XPathExpression _operand;

	private XPathOperator _op;

	private XPathUnaryExpression()
	{
	}

	public XPathUnaryExpression(XPathExpression operand, XPathOperator op)
	{
		_operand = operand;
		_op = op;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public override XPathResult Evaluate(XObject node)
	{
		XPathResult xPathResult = _operand.Evaluate(node);
		XPathOperator op = _op;
		if (op == XPathOperator.UnaryMinus)
		{
			if (xPathResult.Type != XPathResultType.Numeric)
			{
				throw new NotSupportedException("- operation is supported only on numerics");
			}
			return new XPathResult(0.0 - (double)xPathResult);
		}
		throw new NotSupportedException("Unknown unary operation");
	}
}

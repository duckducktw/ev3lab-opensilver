using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.XPath;
using CodePlex.XPathParser;

namespace NationalInstruments.LabVIEW.CoreRuntime.Internal.XPathEvaluator;

internal class XPathEvaluator : IXPathBuilder<XPathExpression>
{
	public void StartBuild()
	{
	}

	public XPathExpression EndBuild(XPathExpression result)
	{
		return result;
	}

	public XPathExpression String(string value)
	{
		return new XPathStringExpression(value);
	}

	public XPathExpression Number(string value)
	{
		return new XPathNumericrExpression(value);
	}

	public XPathExpression Operator(XPathOperator op, XPathExpression left, XPathExpression right)
	{
		if (op == XPathOperator.Minus)
		{
			return new XPathUnaryExpression(left, op);
		}
		return new XPathBinaryExpression(left, op, right);
	}

	public XPathExpression Axis(XPathAxis xpathAxis, XPathNodeType nodeType, string prefix, string name)
	{
		return new XPathAxisExpression(xpathAxis, nodeType, name, string.IsNullOrEmpty(prefix) ? null : prefix);
	}

	public XPathExpression JoinStep(XPathExpression left, XPathExpression right)
	{
		return new XPathStepExpression(left, right);
	}

	public XPathExpression Predicate(XPathExpression node, XPathExpression condition, bool reverseStep)
	{
		return new XPathPredicateExpression(node, condition, reverseStep);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public XPathExpression Variable(string prefix, string name)
	{
		throw new NotSupportedException("Variables are not currently supported in XML path expressions");
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public XPathExpression Function(string prefix, string name, IList<XPathExpression> args)
	{
		throw new NotSupportedException("Functions are not currently supported in XML path expressions");
	}
}

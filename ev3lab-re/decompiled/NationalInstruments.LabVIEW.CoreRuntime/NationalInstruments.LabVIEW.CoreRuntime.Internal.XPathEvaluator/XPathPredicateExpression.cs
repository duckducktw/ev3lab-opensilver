using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Linq;

namespace NationalInstruments.LabVIEW.CoreRuntime.Internal.XPathEvaluator;

internal class XPathPredicateExpression : XPathExpression
{
	private XPathExpression _nodeExpr;

	private XPathExpression _conditionExpr;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private bool _reverseAxis;

	private XPathPredicateExpression()
	{
	}

	public XPathPredicateExpression(XPathExpression nodeExpr, XPathExpression conditionExpr, bool reverseAxis)
	{
		_nodeExpr = nodeExpr;
		_conditionExpr = conditionExpr;
		_reverseAxis = reverseAxis;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public override XPathResult Evaluate(XObject node)
	{
		if (_nodeExpr == null)
		{
			throw new ArgumentException("Node expression not specified");
		}
		XPathResult xPathResult = _nodeExpr.Evaluate(node);
		if (xPathResult.Type != XPathResultType.NodeSet)
		{
			throw new NotSupportedException("Result from node expression test is not of node set type");
		}
		if (_conditionExpr == null)
		{
			return xPathResult;
		}
		IEnumerable<XObject> nodeSet = xPathResult.NodeSet;
		List<XObject> list = new List<XObject>();
		int num = 1;
		foreach (XObject item in nodeSet)
		{
			bool flag = false;
			XPathResult xPathResult2 = _conditionExpr.Evaluate(item);
			if (xPathResult2.Type == XPathResultType.Boolean)
			{
				flag = (bool)xPathResult2;
			}
			else if (xPathResult2.Type == XPathResultType.Numeric)
			{
				flag = (double)xPathResult2 == (double)num;
			}
			else if (xPathResult2.Type == XPathResultType.NodeSet)
			{
				list.AddRange(xPathResult2.NodeSet);
			}
			num++;
			if (flag)
			{
				list.Add(item);
			}
		}
		return new XPathResult(list);
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Linq;
using CodePlex.XPathParser;

namespace NationalInstruments.LabVIEW.CoreRuntime.Internal.XPathEvaluator;

internal class XPathStepExpression : XPathExpression
{
	private XPathExpression _axis;

	private XPathExpression _predicate;

	private XPathStepExpression()
	{
	}

	public XPathStepExpression(XPathExpression axis, XPathExpression predicate)
	{
		_axis = axis;
		_predicate = predicate;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public override XPathResult Evaluate(XObject node)
	{
		if (_axis == null)
		{
			throw new ArgumentException("Axis not specified");
		}
		XPathResult xPathResult = _axis.Evaluate(node);
		if (xPathResult.Type != XPathResultType.NodeSet)
		{
			throw new NotSupportedException("Result from node test is not of node set type");
		}
		if (_predicate == null)
		{
			return xPathResult;
		}
		XPathStepExpression xPathStepExpression = _predicate as XPathStepExpression;
		if (node == node.Document.Root && xPathStepExpression != null)
		{
			XPathAxisExpression xPathAxisExpression = xPathStepExpression._axis as XPathAxisExpression;
			if (xPathStepExpression._axis != null && xPathAxisExpression != null && xPathAxisExpression.AxisType == XPathAxis.Child)
			{
				XName xName = null;
				if (xPathAxisExpression.NameSpacePrefix != null)
				{
					xName = XName.Get(xPathAxisExpression.Name, node.Document.Root.GetNamespaceOfPrefix(xPathAxisExpression.NameSpacePrefix).NamespaceName);
				}
				else
				{
					string namespaceName = node.Document.Root.GetDefaultNamespace().NamespaceName;
					xName = XName.Get(xPathAxisExpression.Name, namespaceName);
				}
				if (xName == node.Document.Root.Name)
				{
					_predicate = xPathStepExpression._predicate;
				}
			}
		}
		IEnumerable<XObject> nodeSet = xPathResult.NodeSet;
		List<XObject> list = new List<XObject>();
		int num = 1;
		foreach (XObject item in nodeSet)
		{
			bool flag = false;
			XPathResult xPathResult2 = _predicate.Evaluate(item);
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

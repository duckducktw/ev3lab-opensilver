using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;
using CodePlex.XPathParser;
using NationalInstruments.LabVIEW.CoreRuntime.Internal.XPathEvaluator;

namespace NationalInstruments.Internal;

internal static class ExtensionMethods
{
	public static string GetContentString(this XObject node)
	{
		switch (node.NodeType)
		{
		case XmlNodeType.Attribute:
			return ((XAttribute)node).Value;
		case XmlNodeType.Text:
		case XmlNodeType.CDATA:
			return ((XText)node).Value;
		case XmlNodeType.Comment:
			return ((XComment)node).Value;
		case XmlNodeType.Element:
			return ((XElement)node).Value;
		default:
			return node.ToString();
		}
	}

	public static IEnumerable<XObject> XPathEvaluate2(this XNode node, string xPathExpression)
	{
		XPathExpression xPathExpression2 = new XPathParser<XPathExpression>().Parse(xPathExpression, new XPathEvaluator());
		if (xPathExpression2 != null)
		{
			XPathResult xPathResult = xPathExpression2.Evaluate(node);
			return xPathResult.NodeSet;
		}
		return null;
	}
}

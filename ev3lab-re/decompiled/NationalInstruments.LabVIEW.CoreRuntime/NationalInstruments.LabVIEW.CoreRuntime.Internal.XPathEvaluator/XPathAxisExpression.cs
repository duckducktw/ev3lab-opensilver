using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using CodePlex.XPathParser;

namespace NationalInstruments.LabVIEW.CoreRuntime.Internal.XPathEvaluator;

internal class XPathAxisExpression : XPathExpression
{
	private XPathAxis _axis;

	private string _name;

	private string _nameSpaceNamePrefix;

	private XPathNodeType _nodeType;

	public XPathAxis AxisType => _axis;

	public string Name => _name;

	public string NameSpacePrefix => _nameSpaceNamePrefix;

	private XPathAxisExpression()
	{
	}

	public XPathAxisExpression(XPathAxis axis, XPathNodeType nodeType, string name, string nameSpacePrefix)
	{
		_axis = axis;
		_name = name;
		_nameSpaceNamePrefix = nameSpacePrefix;
		_nodeType = nodeType;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	private static XmlNodeType XPathToXmlNodeType(XPathNodeType type)
	{
		switch (type)
		{
		case XPathNodeType.Attribute:
		case XPathNodeType.Namespace:
			return XmlNodeType.Attribute;
		case XPathNodeType.Comment:
			return XmlNodeType.Comment;
		case XPathNodeType.Root:
		case XPathNodeType.Element:
			return XmlNodeType.Element;
		case XPathNodeType.ProcessingInstruction:
			return XmlNodeType.ProcessingInstruction;
		case XPathNodeType.SignificantWhitespace:
			return XmlNodeType.SignificantWhitespace;
		case XPathNodeType.Text:
			return XmlNodeType.Text;
		case XPathNodeType.Whitespace:
			return XmlNodeType.Whitespace;
		default:
			throw new NotSupportedException("Type \"all\" cannot be converted to xml node type");
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public override XPathResult Evaluate(XObject curNode)
	{
		XNode xNode = curNode as XNode;
		XElement xElement = curNode as XElement;
		XName xName = null;
		XElement parent = curNode.Parent;
		XAttribute xAttribute = curNode as XAttribute;
		XName xName2 = ((xElement != null) ? xElement.Name : xAttribute?.Name);
		if (_name != null)
		{
			if (_nameSpaceNamePrefix == null)
			{
				xName = XName.Get(_name);
			}
			else
			{
				XNamespace namespaceOfPrefix = ((xElement == null) ? parent : xElement).GetNamespaceOfPrefix(_nameSpaceNamePrefix);
				if (namespaceOfPrefix == null)
				{
					return new XPathResult(new List<XObject>());
				}
				xName = XName.Get(_name, namespaceOfPrefix.NamespaceName);
			}
		}
		IEnumerable<XObject> enumerable = new List<XObject>();
		switch (_axis)
		{
		case XPathAxis.Ancestor:
		{
			if (xNode != null)
			{
				enumerable = GetNamedNodes(xNode.Ancestors(), xName);
				break;
			}
			XPathAxisExpression xPathAxisExpression = new XPathAxisExpression(XPathAxis.AncestorOrSelf, _nodeType, _name, _nameSpaceNamePrefix);
			return xPathAxisExpression.Evaluate(parent);
		}
		case XPathAxis.AncestorOrSelf:
		{
			XPathAxisExpression xPathAxisExpression2 = new XPathAxisExpression(XPathAxis.Ancestor, _nodeType, _name, _nameSpaceNamePrefix);
			IEnumerable<XObject> enumerable2 = (IEnumerable<XObject>)xPathAxisExpression2.Evaluate(curNode);
			if (xName2 == xName)
			{
				List<XObject> list5 = enumerable2.ToList();
				list5.Insert(0, curNode);
				enumerable = list5;
			}
			else
			{
				enumerable = enumerable2;
			}
			break;
		}
		case XPathAxis.Attribute:
			if (xElement != null)
			{
				if (xElement.GetDefaultNamespace() == xName.Namespace)
				{
					xName = XName.Get(xName.LocalName);
				}
				enumerable = xElement.Attributes(xName).Cast<XObject>();
			}
			break;
		case XPathAxis.Child:
			if (xElement != null)
			{
				if (xElement == xElement.Document.Root && xElement.Name == xName)
				{
					List<XObject> list4 = new List<XObject>(1);
					list4.Add(xElement);
					enumerable = list4;
				}
				else
				{
					enumerable = GetNamedNodes(xElement.Elements(), xName);
				}
			}
			break;
		case XPathAxis.Descendant:
			if (xElement != null)
			{
				enumerable = GetNamedNodes(xElement.Descendants(), xName);
			}
			break;
		case XPathAxis.DescendantOrSelf:
			if (xElement != null)
			{
				enumerable = GetNamedNodes(xElement.DescendantsAndSelf(), xName);
			}
			break;
		case XPathAxis.Following:
			if (xElement != null)
			{
				enumerable = GetFollowingNodes(xElement);
			}
			break;
		case XPathAxis.FollowingSibling:
			if (xNode != null)
			{
				enumerable = xNode.NodesAfterSelf().Cast<XObject>();
			}
			break;
		case XPathAxis.Namespace:
			throw new NotSupportedException("Namespace axis is not supported.");
		case XPathAxis.Parent:
		{
			List<XObject> list3 = new List<XObject>(1);
			list3.Add(parent);
			enumerable = list3;
			break;
		}
		case XPathAxis.Preceding:
			if (xElement != null)
			{
				enumerable = GetPrecedingNodes(xElement);
			}
			break;
		case XPathAxis.PrecedingSibling:
			if (xNode != null)
			{
				enumerable = xNode.NodesBeforeSelf().Reverse().Cast<XObject>();
			}
			break;
		case XPathAxis.Root:
		{
			List<XObject> list2 = new List<XObject>(1);
			list2.Add(curNode.Document.Root);
			enumerable = list2;
			break;
		}
		case XPathAxis.Self:
		{
			List<XObject> list = new List<XObject>(1);
			list.Add(curNode);
			enumerable = list;
			break;
		}
		default:
			throw new NotSupportedException("Unknown axis type");
		}
		if (_nodeType != XPathNodeType.All)
		{
			IEnumerable<XObject> result = enumerable.Where((XObject c) => c.NodeType == XPathToXmlNodeType(_nodeType));
			return new XPathResult(result);
		}
		return new XPathResult(enumerable);
	}

	private static IEnumerable<XObject> GetFollowingNodes(XElement curNode)
	{
		List<XObject> list = new List<XObject>();
		foreach (XNode item in curNode.NodesAfterSelf())
		{
			if (item is XElement xElement)
			{
				list.AddRange(xElement.DescendantsAndSelf().Cast<XObject>());
			}
			else
			{
				list.Add(item);
			}
		}
		if (curNode.Parent != null)
		{
			list.AddRange(GetFollowingNodes(curNode.Parent));
		}
		return list;
	}

	private static IEnumerable<XObject> GetPrecedingNodes(XElement curNode)
	{
		List<XObject> list = new List<XObject>();
		foreach (XNode item in curNode.NodesBeforeSelf())
		{
			if (item is XElement xElement)
			{
				list.InsertRange(0, xElement.DescendantsAndSelf().Reverse().Cast<XObject>());
			}
			else
			{
				list.Insert(0, item);
			}
		}
		if (curNode.Parent != null)
		{
			list.AddRange(GetPrecedingNodes(curNode.Parent));
		}
		return list;
	}

	private static IEnumerable<XObject> GetNamedNodes(IEnumerable<XElement> nodes, XName name)
	{
		if (name == null)
		{
			return nodes.Cast<XObject>();
		}
		List<XObject> list = new List<XObject>();
		foreach (XElement node in nodes)
		{
			if (node.Name == name || (node.GetDefaultNamespace().NamespaceName == node.Name.NamespaceName && name.Namespace == XNamespace.None && name.LocalName == node.Name.LocalName))
			{
				list.Add(node);
			}
		}
		return list;
	}
}

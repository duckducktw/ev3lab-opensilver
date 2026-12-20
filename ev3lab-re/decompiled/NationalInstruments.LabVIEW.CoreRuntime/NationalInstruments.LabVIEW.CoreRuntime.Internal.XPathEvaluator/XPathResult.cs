using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using NationalInstruments.Internal;

namespace NationalInstruments.LabVIEW.CoreRuntime.Internal.XPathEvaluator;

internal class XPathResult
{
	private object _result;

	private XPathResultType _type;

	public XPathResultType Type => _type;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public IEnumerable<XObject> NodeSet
	{
		get
		{
			if (Type != XPathResultType.NodeSet)
			{
				throw new NotSupportedException("Cannot convert result to node set");
			}
			return (IEnumerable<XObject>)_result;
		}
	}

	public XPathResult(string result)
	{
		_result = result;
		_type = XPathResultType.String;
	}

	public XPathResult(double result)
	{
		_result = result;
		_type = XPathResultType.Numeric;
	}

	public XPathResult(bool result)
	{
		_result = result;
		_type = XPathResultType.Boolean;
	}

	public XPathResult(IEnumerable<XNode> result)
	{
		_result = result.Cast<XObject>();
		_type = XPathResultType.NodeSet;
	}

	public XPathResult(IEnumerable<XAttribute> result)
	{
		_result = result.Cast<XObject>();
		_type = XPathResultType.NodeSet;
	}

	public XPathResult(IEnumerable<XElement> result)
	{
		_result = result.Cast<XObject>();
		_type = XPathResultType.NodeSet;
	}

	public XPathResult(IEnumerable<XObject> result)
	{
		_result = result;
		_type = XPathResultType.NodeSet;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public static explicit operator string(XPathResult result)
	{
		if (result == null)
		{
			throw new ArgumentException("Result is null");
		}
		switch (result.Type)
		{
		case XPathResultType.Boolean:
			if (!(bool)result)
			{
				return "False";
			}
			return "True";
		case XPathResultType.Numeric:
			return ((double)result).ToString(CultureInfo.InvariantCulture);
		case XPathResultType.NodeSet:
		{
			IEnumerable<XObject> nodeSet = result.NodeSet;
			if (nodeSet.Count() > 0)
			{
				return nodeSet.ElementAt(0).GetContentString();
			}
			return string.Empty;
		}
		case XPathResultType.String:
			return (string)result._result;
		default:
			throw new NotSupportedException("Unknown type, cannot convert to string");
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Double.TryParse(System.String,System.Double@)", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public static explicit operator double(XPathResult result)
	{
		double result2 = 0.0;
		if (result == null)
		{
			throw new ArgumentException("Result is null");
		}
		switch (result.Type)
		{
		case XPathResultType.Boolean:
			return ((bool)result) ? 1 : 0;
		case XPathResultType.Numeric:
			return (double)result._result;
		case XPathResultType.NodeSet:
		{
			IEnumerable<XObject> nodeSet = result.NodeSet;
			if (nodeSet.Count() > 0)
			{
				double.TryParse(nodeSet.ElementAt(0).GetContentString(), out result2);
			}
			return result2;
		}
		case XPathResultType.String:
			double.TryParse((string)result, out result2);
			return result2;
		default:
			throw new NotSupportedException("Unknown type, cannot convert to numeric");
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public static explicit operator bool(XPathResult result)
	{
		if (result == null)
		{
			throw new ArgumentException("Result is null");
		}
		switch (result.Type)
		{
		case XPathResultType.Boolean:
			return (bool)result._result;
		case XPathResultType.Numeric:
			return (double)result != 0.0;
		case XPathResultType.NodeSet:
		{
			IEnumerable<XObject> nodeSet = result.NodeSet;
			return nodeSet.Count() > 0;
		}
		case XPathResultType.String:
			return bool.Parse((string)result);
		default:
			throw new NotSupportedException("Unknown type, cannot convert to boolean");
		}
	}

	public bool Equals(XPathResult operand)
	{
		if (_type == XPathResultType.NodeSet && operand._type == XPathResultType.NodeSet)
		{
			IEnumerable<XObject> nodeSet = operand.NodeSet;
			if (NodeSet.Count() != nodeSet.Count())
			{
				return false;
			}
			for (int i = 0; i < NodeSet.Count(); i++)
			{
				if (NodeSet.ElementAt(i) != nodeSet.ElementAt(i))
				{
					return false;
				}
			}
			return true;
		}
		if (_type == XPathResultType.NodeSet)
		{
			foreach (XObject item in NodeSet)
			{
				string contentString = item.GetContentString();
				switch (operand._type)
				{
				case XPathResultType.Boolean:
					if (bool.Parse(contentString) == (bool)operand)
					{
						return true;
					}
					break;
				case XPathResultType.Numeric:
					if (double.Parse(contentString, CultureInfo.InvariantCulture) == (double)operand)
					{
						return true;
					}
					break;
				default:
					if (contentString == (string)operand)
					{
						return true;
					}
					break;
				}
			}
			return false;
		}
		if (operand._type == XPathResultType.NodeSet)
		{
			return operand.Equals(this);
		}
		return _type switch
		{
			XPathResultType.Boolean => (bool)this == (bool)operand, 
			XPathResultType.String => (string)this == (string)operand, 
			XPathResultType.Numeric => (double)this == (double)operand, 
			_ => false, 
		};
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	public static XPathResult operator |(XPathResult leftOperand, XPathResult rightOperand)
	{
		if (leftOperand.Type != XPathResultType.NodeSet || rightOperand.Type != XPathResultType.NodeSet)
		{
			throw new NotSupportedException("| operation is supported only on node-sets");
		}
		return new XPathResult(leftOperand.NodeSet.Union(rightOperand.NodeSet));
	}
}

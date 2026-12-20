using System.Xml.Linq;

namespace NationalInstruments.LabVIEW.CoreRuntime.Internal.XPathEvaluator;

internal class XPathStringExpression : XPathExpression
{
	private string _value;

	public XPathStringExpression(string str)
	{
		_value = str;
	}

	public override XPathResult Evaluate(XObject node)
	{
		return new XPathResult(_value);
	}
}

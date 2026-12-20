using System.Diagnostics.CodeAnalysis;
using System.Xml.Linq;

namespace NationalInstruments.LabVIEW.CoreRuntime.Internal.XPathEvaluator;

internal class XPathNumericrExpression : XPathExpression
{
	private double _value;

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Double.TryParse(System.String,System.Double@)", Justification = "TODO")]
	public XPathNumericrExpression(string number)
	{
		double.TryParse(number, out _value);
	}

	public override XPathResult Evaluate(XObject node)
	{
		return new XPathResult(_value);
	}
}

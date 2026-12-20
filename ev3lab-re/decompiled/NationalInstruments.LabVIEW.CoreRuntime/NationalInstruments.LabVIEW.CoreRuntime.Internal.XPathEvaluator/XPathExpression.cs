using System.Xml.Linq;

namespace NationalInstruments.LabVIEW.CoreRuntime.Internal.XPathEvaluator;

internal abstract class XPathExpression
{
	public abstract XPathResult Evaluate(XObject node);
}

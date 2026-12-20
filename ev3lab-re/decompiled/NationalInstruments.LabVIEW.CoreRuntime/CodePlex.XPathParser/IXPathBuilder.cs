using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.XPath;

namespace CodePlex.XPathParser;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public interface IXPathBuilder<TNode>
{
	void StartBuild();

	TNode EndBuild(TNode result);

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "String", Justification = "TODO")]
	TNode String(string value);

	TNode Number(string value);

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Operator", Justification = "TODO")]
	TNode Operator(XPathOperator op, TNode left, TNode right);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "xpath", Justification = "TODO")]
	TNode Axis(XPathAxis xpathAxis, XPathNodeType nodeType, string prefix, string name);

	TNode JoinStep(TNode left, TNode right);

	TNode Predicate(TNode node, TNode condition, bool reverseStep);

	TNode Variable(string prefix, string name);

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Function", Justification = "TODO")]
	TNode Function(string prefix, string name, IList<TNode> args);
}

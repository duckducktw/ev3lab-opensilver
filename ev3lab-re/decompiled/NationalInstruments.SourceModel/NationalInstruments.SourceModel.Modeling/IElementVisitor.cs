using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Modeling;

public interface IElementVisitor
{
	ElementVisitorBaseCalling BaseCalling { get; }

	void VisitElement(Element element);

	void VisitMergeScript(MergeScript mergeScript);

	void VisitNode(Node node);

	void VisitSourceFile(SourceFile sourceFile);

	void VisitWire(Wire wire);

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Structure", Justification = "This is an acceptable name")]
	void VisitStructure(Structure structure);

	void VisitDiagram(Diagram diagram);

	void VisitBorderNode(BorderNode borderNode);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "n", Justification = "No other name works well")]
	void VisitNamespace(Namespace n);

	void VisitXamlElement(XamlElement xamlElement);

	void VisitContent(Content content);

	void VisitDefinition(Definition definition);

	void VisitRootDiagram(RootDiagram rootDiagram);

	void VisitRootScope(RootScope rootScope);

	void VisitNestedDiagram(NestedDiagram nestedDiagram);

	void VisitWireJoint(WireJoint wireJoint);

	void VisitWireSegment(WireSegment wireSegment);

	void VisitTerminal(Terminal terminal);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	void VisitWireable(Wireable wireable);

	void VisitConnectable(Connectable connectable);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	void VisitWireableTerminal(WireableTerminal wireableTerminal);

	void VisitWireTerminal(WireTerminal wireTerminal);

	void VisitBorderNodeTerminal(BorderNodeTerminal borderNodeTerminal);

	void VisitTunnel(Tunnel tunnel);

	void VisitSimpleTunnel(SimpleTunnel simpleTunnel);

	void VisitSimpleStructure(SimpleStructure simpleStructure);

	void VisitNodeTerminal(NodeTerminal nodeTerminal);
}

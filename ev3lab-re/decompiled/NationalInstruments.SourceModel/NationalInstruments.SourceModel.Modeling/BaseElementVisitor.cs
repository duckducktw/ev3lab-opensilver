using System;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Modeling;

public abstract class BaseElementVisitor : IElementVisitor
{
	public abstract ElementVisitorBaseCalling BaseCalling { get; }

	public virtual void VisitElement(Element element)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitMergeScript(MergeScript mergeScript)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitNode(Node node)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitSourceFile(SourceFile sourceFile)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitWire(Wire wire)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitStructure(Structure structure)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitDiagram(Diagram diagram)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitBorderNode(BorderNode borderNode)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitNamespace(Namespace n)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitXamlElement(XamlElement xamlElement)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitContent(Content content)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitDefinition(Definition definition)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitRootDiagram(RootDiagram rootDiagram)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitRootScope(RootScope rootScope)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitNestedDiagram(NestedDiagram nestedDiagram)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitWireJoint(WireJoint wireJoint)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitWireSegment(WireSegment wireSegment)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitTerminal(Terminal terminal)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitWireable(Wireable wireable)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitConnectable(Connectable connectable)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitWireableTerminal(WireableTerminal wireableTerminal)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitWireTerminal(WireTerminal wireTerminal)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitBorderNodeTerminal(BorderNodeTerminal borderNodeTerminal)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitTunnel(Tunnel tunnel)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitSimpleTunnel(SimpleTunnel simpleTunnel)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitSimpleStructure(SimpleStructure simpleStructure)
	{
		throw new NotImplementedException();
	}

	public virtual void VisitNodeTerminal(NodeTerminal nodeTerminal)
	{
		throw new NotImplementedException();
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "TODO")]
public class RootDiagram : Diagram, IQualifiedObject
{
	private const string BaseQualifiedName = "__RootDiagram__";

	private QualifiedName _name;

	public QualifiedName Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public IQualifiedScope ParentScope => this.GetParentScope();

	public RootDiagram()
	{
		Identifier = "root";
		_name = new QualifiedName("root");
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public WiringResult WireBetween(IWiringStart start, IWiringEnd end, IList<DiagramPoint> userPoints)
	{
		if (start == null)
		{
			throw new ArgumentNullException("start");
		}
		if (end == null)
		{
			throw new ArgumentNullException("end");
		}
		if (userPoints.Count < 2)
		{
			throw new ArgumentException("There must be at least two task points", "userPoints");
		}
		WireRouteHint anyDirection = WireRouteHint.AnyDirection;
		WiringContext wiringContext = start.StartWiring(WiringScope.InterDiagram, WireDanglingEndHandling.Clip, userPoints[0]);
		for (int i = 1; i < userPoints.Count - 1; i++)
		{
			wiringContext.TackCurrentWire(anyDirection, userPoints[i], WiringTackBehavior.HitVisibleDiagram);
		}
		return end.EndWiring(wiringContext, anyDirection, userPoints[userPoints.Count - 1]);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public WiringResult WireBetween(IWiringStart start, IWiringEnd end)
	{
		if (start == null)
		{
			throw new ArgumentNullException("start");
		}
		if (end == null)
		{
			throw new ArgumentNullException("end");
		}
		WiringContext context = start.StartWiring(WiringScope.InterDiagram, WireDanglingEndHandling.Clip);
		return end.EndWiring(context, WireRouteHint.AnyDirection);
	}

	public WiringResult WireBetweenNoAutoRouting(IWiringStart start, IWiringEnd end)
	{
		if (start == null)
		{
			throw new ArgumentNullException("start");
		}
		if (end == null)
		{
			throw new ArgumentNullException("end");
		}
		bool autoRoutingEnabled = start.WiringBehavior.AutoRoutingEnabled;
		start.WiringBehavior.AutoRoutingEnabled = false;
		WiringResult result = WireBetween(start, end);
		start.WiringBehavior.AutoRoutingEnabled = autoRoutingEnabled;
		return result;
	}

	public WiringResult WireBetween(string startIdentifierPath, string endIdentifierPath)
	{
		return WireBetween(GetTerminalWithPath(startIdentifierPath), GetTerminalWithPath(endIdentifierPath));
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public void EnforceWireConstraints(Wire wire)
	{
		wire.GetWiringBehavior().SimplifyWire(wire, null, WireOverlapHandling.Collapse, WireDanglingEndHandling.Clip);
	}

	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Parent == null || !(Parent is Structure), "invalid parent; must not be structure");
		context.Assert(Terminals.Count == 0, "invalid terminals, root diagrams do not have terminals");
		return base.CheckModel(context);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitRootDiagram(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	protected override void OnFirstAttach(ContentState oldState)
	{
		base.OnFirstAttach(oldState);
		IQualifiedScope parentScope = ParentScope;
		if (parentScope != null && _name.ToString() == "root")
		{
			_name = new QualifiedName(parentScope.GetUniqueName("__RootDiagram__"));
		}
	}
}

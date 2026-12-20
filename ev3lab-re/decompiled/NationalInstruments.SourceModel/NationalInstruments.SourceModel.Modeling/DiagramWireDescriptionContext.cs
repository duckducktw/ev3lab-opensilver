using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public class DiagramWireDescriptionContext : IWireDescriptionContext
{
	private Diagram _wireParentDiagram;

	public DiagramWireDescriptionContext(Diagram wireParentDiagram)
	{
		_wireParentDiagram = wireParentDiagram;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public bool TryGetWireableTerminal(string connectablId, string terminalId, out WireableTerminal terminal)
	{
		terminal = null;
		if (_wireParentDiagram.TryGetWireable(connectablId, out var wireable))
		{
			terminal = wireable.WireableTerminals.Where((WireableTerminal t) => t.Identifier == terminalId).FirstOrDefault();
			return terminal != null;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public WireableTerminal GetWireableTerminal(string connectablId, string terminalId)
	{
		Wireable wireable = _wireParentDiagram.GetWireable(connectablId);
		return wireable.WireableTerminals.Where((WireableTerminal t) => t.Identifier == terminalId).FirstOrDefault();
	}

	public bool ValidateSegment(Point p1, Point p2, IWiringBehavior wiringBehavior)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (_wireParentDiagram.Model == null)
		{
			return true;
		}
		IWiringBehavior wiringBehavior2 = ((wiringBehavior != null) ? wiringBehavior : _wireParentDiagram.Model.DefaultWiringBehavior);
		return wiringBehavior2.ValidateSegmentPoints(new DiagramPoint(_wireParentDiagram, p1), new DiagramPoint(_wireParentDiagram, p2));
	}

	public void SimplifyWire(Wire wire)
	{
		wire.GetWiringBehavior()?.SimplifyWire(wire, null, WireOverlapHandling.Collapse, WireDanglingEndHandling.None);
	}

	public bool ShapeWire(Wire wire)
	{
		wire.Shape(wire.Joints.Where((WireJoint j) => j.Terminating).Select((Func<WireJoint, IWireShapingElement>)((WireJoint j) => j.Terminal.ConnectedWireableTerminal)), simplifyWire: true);
		return true;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public bool PatchUpBadWireWithJoints(WireDescription unfinishedWire)
	{
		if (_wireParentDiagram.RootDiagram == null)
		{
			return false;
		}
		if (unfinishedWire.Operations.Count != 0)
		{
			unfinishedWire.Wire.Delete();
			IEnumerable<WireableTerminal> validTerminals = unfinishedWire.GetValidTerminals(this);
			if (validTerminals.Count() > 1)
			{
				IWiringStart wiringStart = validTerminals.First();
				Wire wire = null;
				foreach (WireableTerminal item in validTerminals.Skip(1))
				{
					WiringContext context = wiringStart.StartWiring(WiringScope.IntraDiagram, WireDanglingEndHandling.Clip);
					WiringResult wiringResult = item.EndWiring(context, WireRouteHint.AnyDirection);
					wire = wiringResult.Joints.Select((WireJoint j) => j.Wire).Distinct().First();
				}
				wire.Identifier = unfinishedWire.Wire.Identifier;
				wire.ReportError("FileFormat", 6, new string[0]);
			}
			else
			{
				IEnumerable<Terminal> existingTerminals = unfinishedWire.GetExistingTerminals(this);
				if (existingTerminals.Any())
				{
					foreach (Terminal item2 in existingTerminals)
					{
						item2.ReportError("FileFormat", 6, new string[0]);
						item2.ConnectedTerminal = null;
					}
				}
			}
		}
		return true;
	}
}

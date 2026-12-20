using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Connectables", Justification = "TODO")]
public class ConnectablesWireDescriptionContext : IWireDescriptionContext
{
	private List<Wireable> _wireables;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireables", Justification = "TODO")]
	public ConnectablesWireDescriptionContext(IEnumerable<Wireable> wireables)
	{
		_wireables = new List<Wireable>(wireables);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public bool TryGetWireableTerminal(string wireableId, string terminalId, out WireableTerminal terminal)
	{
		terminal = null;
		return _wireables.FirstOrDefault((Wireable c) => c.Identifier == wireableId)?.TryGetWireableTerminal(terminalId, out terminal) ?? (from b in _wireables.OfType<Structure>().SelectMany((Structure s) => s.BorderNodes)
			where b.Identifier == wireableId
			select b).FirstOrDefault()?.TryGetWireableTerminal(terminalId, out terminal) ?? false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "wireable", Justification = "TODO")]
	public WireableTerminal GetWireableTerminal(string wireableId, string terminalId)
	{
		if (TryGetWireableTerminal(wireableId, terminalId, out var terminal))
		{
			return terminal;
		}
		throw new InvalidOperationException("Cannot find wireable with terminal");
	}

	public bool ValidateSegment(Point p1, Point p2, IWiringBehavior wiringBehavior)
	{
		return true;
	}

	public void SimplifyWire(Wire wire)
	{
	}

	public bool ShapeWire(Wire wire)
	{
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public bool PatchUpBadWireWithJoints(WireDescription unfinishedWire)
	{
		return false;
	}
}

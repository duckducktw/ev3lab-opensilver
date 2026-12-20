using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
public abstract class Wireable : Connectable
{
	private TypeFilteredCollection<WireableTerminal, Element> _wireableTerminals;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Aggregrate", Justification = "TODO")]
	public abstract bool Aggregrate { get; }

	public IEnumerable<Wire> AdjacentWires
	{
		get
		{
			List<Wire> returnedWires = new List<Wire>();
			foreach (WireableTerminal terminal in WireableTerminals)
			{
				if (terminal.Connected)
				{
					Wire wire = terminal.ConnectedWireTerminal.Wire;
					if (!returnedWires.Contains(wire))
					{
						returnedWires.Add(wire);
						yield return wire;
					}
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireables", Justification = "TODO")]
	public IEnumerable<Mapping<WireableTerminal>> AdjacentWireables
	{
		get
		{
			foreach (WireableTerminal terminal in WireableTerminals)
			{
				if (!terminal.Connected)
				{
					continue;
				}
				Wire wire = terminal.ConnectedWireTerminal.Wire;
				foreach (WireTerminal wireTerminal in wire.WireTerminals)
				{
					if (wireTerminal.Connected && !WireableTerminals.Contains(wireTerminal.ConnectedWireableTerminal))
					{
						yield return new Mapping<WireableTerminal>(terminal, wireTerminal.ConnectedWireableTerminal);
					}
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public IList<WireableTerminal> WireableTerminals
	{
		get
		{
			if (_wireableTerminals == null)
			{
				_wireableTerminals = new TypeFilteredCollection<WireableTerminal, Element>(Children);
			}
			return _wireableTerminals;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public WireableTerminal GetWireableTerminal(string identifier)
	{
		try
		{
			return WireableTerminals.First((WireableTerminal t) => t.Identifier.Equals(identifier));
		}
		catch (InvalidOperationException innerException)
		{
			throw new ArgumentException("terminal does not exist", innerException);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public bool TryGetWireableTerminal(string identifier, out WireableTerminal terminal)
	{
		terminal = WireableTerminals.FirstOrDefault((WireableTerminal t) => t.Identifier.Equals(identifier));
		if (terminal == null)
		{
			return false;
		}
		return true;
	}

	public virtual object GetDefaultValueForTerminal(WireableTerminal terminal)
	{
		return null;
	}

	public virtual object GetCurrentValueForTerminal(WireableTerminal terminal)
	{
		return GetDefaultValueForTerminal(terminal);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitWireable(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}
}

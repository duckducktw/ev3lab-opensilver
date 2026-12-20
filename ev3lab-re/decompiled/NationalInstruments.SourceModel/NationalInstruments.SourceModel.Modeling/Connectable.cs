using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("Connectable, Id = {Identifier}")]
public abstract class Connectable : Content
{
	private string _identifier = string.Empty;

	private TypeFilteredCollection<Terminal, Element> _terminals;

	private ReadOnlyDirectedTerminalCollection _inputTerminals;

	private ReadOnlyDirectedTerminalCollection _outputTerminals;

	public bool Connected => Terminals.Any((Terminal t) => t.Connected);

	public string Identifier
	{
		get
		{
			return _identifier;
		}
		set
		{
			if (!_identifier.Equals(value))
			{
				if (!OnIdentifierChanging(value))
				{
					throw new InvalidOperationException("cannot change identifier");
				}
				string identifier = _identifier;
				_identifier = value;
				OnIdentifierChanged(identifier);
				TransactionRecruiter.EnlistPropertyItem(this, "Identifier", identifier, _identifier, (string i, TransactionItemCallbackReason _) =>
				{
					_identifier = i;
				}, TransactionHints.Semantic);
			}
		}
	}

	public string IdentifierPath
	{
		get
		{
			IEnumerable<string> second = from a in GetAncestors().OfType<Diagram>()
				select QualifiedName.EncodeIdentifier(a.Identifier);
			IEnumerable<string> source = Enumerable.Repeat(Identifier, 1).Concat(second).Reverse();
			return string.Join(":", source.ToArray());
		}
	}

	public IParentChildCollection<Terminal> Terminals
	{
		get
		{
			if (_terminals == null)
			{
				_terminals = new TypeFilteredCollection<Terminal, Element>(Children);
			}
			return _terminals;
		}
	}

	public IList<Terminal> InputTerminals
	{
		get
		{
			if (_inputTerminals == null)
			{
				_inputTerminals = new ReadOnlyDirectedTerminalCollection(Terminals, Direction.Input);
			}
			return _inputTerminals;
		}
	}

	public IList<Terminal> OutputTerminals
	{
		get
		{
			if (_outputTerminals == null)
			{
				_outputTerminals = new ReadOnlyDirectedTerminalCollection(Terminals, Direction.Output);
			}
			return _outputTerminals;
		}
	}

	public void Disconnect()
	{
		foreach (Terminal terminal in Terminals)
		{
			terminal.ConnectedTerminal = null;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public sealed override void Replace(Content connectable)
	{
		SwapConnections((Connectable)connectable);
		Disconnect();
		Delete();
	}

	public virtual void SwapConnections(Connectable connectable)
	{
		if (Parent == null)
		{
			throw new InvalidOperationException("cannot replace something without a parent");
		}
		if (connectable.Parent != Parent)
		{
			throw new InvalidOperationException("Nodes must have the same parent to be swapped");
		}
		IEnumerable<Mapping<Terminal>> enumerable = TerminalMapper.GetTerminalMapper(this).MapTerminalsForReplace(Terminals, connectable.Terminals);
		foreach (Mapping<Terminal> item in enumerable)
		{
			if (item.From != null && item.To != null)
			{
				Terminal connectedTerminal = item.From.ConnectedTerminal;
				Terminal connectedTerminal2 = item.To.ConnectedTerminal;
				item.From.ConnectedTerminal = null;
				item.To.ConnectedTerminal = null;
				item.From.ConnectedTerminal = connectedTerminal2;
				item.To.ConnectedTerminal = connectedTerminal;
			}
			else if (item.From != null && item.To == null)
			{
				item.From.ConnectedTerminal = null;
			}
			else if (item.From == null && item.To != null)
			{
				item.To.ConnectedTerminal = null;
			}
		}
	}

	public void RemoveAliasTerminals()
	{
		foreach (Terminal item in Terminals.Where((Terminal t) => t.IsAliased).ToList())
		{
			Terminals.RemoveAlias(item);
		}
	}

	public abstract Terminal CreateTerminal(string identifier);

	public Terminal GetTerminal(string identifier)
	{
		try
		{
			return Terminals.First((Terminal t) => t.Identifier.Equals(identifier));
		}
		catch (InvalidOperationException innerException)
		{
			throw new ArgumentException("terminal does not exist", innerException);
		}
	}

	public bool TryGetTerminal(string identifier, out Terminal terminal)
	{
		terminal = Terminals.FirstOrDefault((Terminal t) => t.Identifier.Equals(identifier));
		if (terminal == null)
		{
			return false;
		}
		return true;
	}

	public IEnumerable<Connectable> EnumerateBreadthFirstGraph()
	{
		HashSet<Element> visitedNodes = new HashSet<Element>();
		Queue<Connectable> nodes = new Queue<Connectable>();
		visitedNodes.Add(this);
		nodes.Enqueue(this);
		yield return this;
		while (nodes.Count > 0)
		{
			Connectable node = nodes.Dequeue();
			IEnumerable<Connectable> children = from term in node.Terminals
				where term.Connected && !visitedNodes.Contains(term.ConnectedTerminal.Parent)
				select term.ConnectedTerminal.Connectable;
			foreach (Connectable child in children)
			{
				visitedNodes.Add(child);
				nodes.Enqueue(child);
				yield return child;
			}
		}
	}

	public IEnumerable<Connectable> EnumerateDepthFirstGraph()
	{
		HashSet<Element> visitedNodes = new HashSet<Element>();
		Stack<Connectable> stack = new Stack<Connectable>();
		stack.Push(this);
		while (stack.Count > 0)
		{
			Connectable node = stack.Pop();
			visitedNodes.Add(node);
			yield return node;
			IEnumerable<Connectable> children = from term in node.Terminals
				where term.Connected && !visitedNodes.Contains(term.ConnectedTerminal.Parent)
				select term.ConnectedTerminal.Connectable;
			foreach (Connectable item in children.Reverse())
			{
				stack.Push(item);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static Diagram GetAncestorDiagram(Element oldParent)
	{
		if (oldParent == null)
		{
			return null;
		}
		if (oldParent is Diagram)
		{
			return (Diagram)oldParent;
		}
		return oldParent.GetFirstAncestorOfType<Diagram>();
	}

	protected override void OnDeleting()
	{
		base.OnDeleting();
		Disconnect();
	}

	protected virtual bool OnIdentifierChanging(string newIdentifier)
	{
		return true;
	}

	protected virtual void OnIdentifierChanged(string oldIdentifier)
	{
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitConnectable(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}
}

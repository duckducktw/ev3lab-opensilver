using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public abstract class Node : Element
{
	private Glob _parentGlob;

	internal bool Compiled { get; set; }

	public IList<Terminal> Terminals { get; private set; }

	public virtual bool UsesReturnTerminal => true;

	public Terminal ReturnTerminal
	{
		get
		{
			IEnumerable<Terminal> source = Terminals.Where((Terminal terminal) => terminal.Name == "$$RETURN$$");
			LogicException.Assert(source.Count() <= 1);
			if (source.Count() != 0)
			{
				return source.First();
			}
			return null;
		}
	}

	internal IEnumerable<Terminal> InputTerminals => Terminals.Where((Terminal terminal) => terminal.Direction == TerminalDirection.Input || terminal.InputWire != null);

	public IEnumerable<Terminal> OutputTerminals => Terminals.Where((Terminal terminal) => terminal.Direction == TerminalDirection.Output || terminal.OutputWire != null);

	internal Glob ParentGlob
	{
		get
		{
			if (_parentGlob == null)
			{
				_parentGlob = FindParentOfType<Glob>();
			}
			return _parentGlob;
		}
	}

	internal bool ReadyToCompile
	{
		get
		{
			bool result = true;
			foreach (Terminal inputTerminal in InputTerminals)
			{
				if (inputTerminal.IsInputWired && !inputTerminal.InputWire.InputTerminal.Node.Compiled)
				{
					result = false;
					break;
				}
			}
			return result;
		}
	}

	public int Id { get; private set; }

	protected Node(Element parent, int id, string name)
		: this(parent, id, name, null)
	{
	}

	protected Node(Element parent, int id, string name, IEnumerable<Attribute> attributes)
		: base(parent, name, attributes)
	{
		Terminals = new List<Terminal>();
		Id = id;
		_parentGlob = parent as Glob;
	}

	internal abstract void Compile(ILGeneratorWrapper generator);

	internal virtual void CompileTypes(TypeBuilderInfo typeBuilderInfo)
	{
	}

	public Terminal CreateTerminal(string name, IDataType type, Terminal connectedTerminal)
	{
		return CreateTerminal(name, type, connectedTerminal, null);
	}

	public Terminal CreateTerminal(IDataType type, Terminal connectedTerminal)
	{
		return CreateTerminal(null, type, connectedTerminal, null);
	}

	public virtual Terminal CreateTerminal(string name, IDataType type, Terminal connectedTerminal, IList<Attribute> attributes)
	{
		if (string.IsNullOrEmpty(name))
		{
			name = "terminal" + Enumerable.Count(Terminals);
		}
		Terminal terminal = new Terminal(this, name, attributes, type, TerminalDirection.Input);
		terminal.ConnectTerminal(connectedTerminal);
		Terminals.Add(terminal);
		return terminal;
	}

	public virtual Terminal CreateInputTerminal(IDataType type)
	{
		return CreateInputTerminal(type, createOutputWire: false);
	}

	public virtual Terminal CreateInputTerminal(IDataType type, bool createOutputWire)
	{
		Terminal terminal = new Terminal(this, "terminal" + Terminals.Count, null, type, TerminalDirection.Input);
		if (createOutputWire)
		{
			terminal.OutputWire = new Wire(Parent, terminal);
		}
		Terminals.Add(terminal);
		return terminal;
	}

	public virtual Terminal CreateReturnTerminal(IDataType type)
	{
		LogicException.Assert(ReturnTerminal == null);
		Terminal terminal = new Terminal(this, "$$RETURN$$", null, type, TerminalDirection.Output);
		terminal.OutputWire = new Wire(Parent, terminal);
		Terminals.Add(terminal);
		return terminal;
	}

	public virtual Terminal CreateOutputTerminal(IDataType type)
	{
		Terminal terminal = new Terminal(this, "terminal" + Terminals.Count, null, type, TerminalDirection.Output);
		terminal.OutputWire = new Wire(Parent, terminal);
		Terminals.Add(terminal);
		return terminal;
	}

	public bool AnyOutputWired()
	{
		foreach (Terminal outputTerminal in OutputTerminals)
		{
			if (outputTerminal.IsOutputWired)
			{
				return true;
			}
		}
		return false;
	}
}

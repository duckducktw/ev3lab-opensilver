using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public abstract class BorderNode : Node
{
	private Dictionary<Diagram, IStackObject> _storageForDiagram = new Dictionary<Diagram, IStackObject>();

	private Dictionary<Diagram, Terminal> _innerTerminalMap = new Dictionary<Diagram, Terminal>();

	public BorderNodeDirection Direction { get; private set; }

	public override bool UsesReturnTerminal => false;

	protected BorderNode(Structure parent, int id, string name, BorderNodeDirection direction)
		: base(parent, id, name)
	{
		Direction = direction;
		parent.AddBorderNode(this);
	}

	public override Terminal CreateTerminal(string name, IDataType type, Terminal connectedTerminal, IList<Attribute> attributes)
	{
		throw new NotImplementedException("This should not be called anymore");
	}

	public override Terminal CreateInputTerminal(IDataType type)
	{
		if (InputTerminals.Count() > ((Structure)Parent).Diagrams.Count)
		{
			throw new LogicException("Border nodes should have only one input");
		}
		Terminal terminal;
		if (Direction == BorderNodeDirection.Input)
		{
			terminal = CreateOuterTerminal(type);
			Terminals.Add(terminal);
		}
		else
		{
			terminal = CreateAndMapInnerTerminal(type);
		}
		return terminal;
	}

	public Terminal GetInnerTerminal(Diagram diagram)
	{
		return _innerTerminalMap[diagram];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetOuterTerminal()
	{
		if (Direction == BorderNodeDirection.Input)
		{
			return InputTerminals.ElementAt(0);
		}
		return OutputTerminals.ElementAt(0);
	}

	public override Terminal CreateReturnTerminal(IDataType type)
	{
		return CreateOutputTerminal(type);
	}

	public override Terminal CreateOutputTerminal(IDataType type)
	{
		if (Direction == BorderNodeDirection.Input)
		{
			return CreateAndMapInnerTerminal(type);
		}
		Terminal terminal = CreateOuterTerminal(type);
		Terminals.Add(terminal);
		return terminal;
	}

	protected Terminal CreateAndMapInnerTerminal(IDataType type)
	{
		Diagram diagram = ((Structure)Parent).Diagrams[_innerTerminalMap.Count];
		Terminal terminal = CreateInnerTerminal(type, diagram);
		Terminals.Add(terminal);
		_innerTerminalMap[diagram] = terminal;
		return terminal;
	}

	internal virtual Terminal CreateInnerTerminal(IDataType type, Diagram diagram)
	{
		Terminal outerTerminal = GetOuterTerminal();
		IStackObject storage;
		if (diagram.ShouldGenerateMethod)
		{
			bool flag = Direction == BorderNodeDirection.Output;
			storage = new Parameter(diagram, outerTerminal.Name, null, type, flag, flag);
		}
		else
		{
			storage = outerTerminal;
		}
		AddStorageForDiagram(diagram, storage);
		if (Direction == BorderNodeDirection.Input)
		{
			Terminal terminal = new Terminal(this, "terminal" + Terminals.Count, null, type, TerminalDirection.Output);
			terminal.OutputWire = new Wire(diagram, terminal);
			return terminal;
		}
		return new Terminal(this, "terminal" + Terminals.Count, null, type, TerminalDirection.Input);
	}

	internal virtual Terminal CreateOuterTerminal(IDataType type)
	{
		if (Direction == BorderNodeDirection.Input)
		{
			return ((Structure)Parent).CreateInputTerminal(type);
		}
		return ((Structure)Parent).CreateOutputTerminal(type);
	}

	internal virtual void Initialize(Diagram diagram)
	{
	}

	internal virtual void Finish(Diagram diagram)
	{
	}

	internal virtual void CompileAtBeginningOfDiagram(Diagram diagram)
	{
	}

	internal virtual void CompileAtEndOfDiagram(Diagram diagram)
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		Compiled = true;
		throw new CompileException("This should never get called.");
	}

	internal IStackObject GetStorageForDiagram(Diagram diagram)
	{
		return _storageForDiagram[diagram];
	}

	protected void AddStorageForDiagram(Diagram diagram, IStackObject storage)
	{
		LogicException.Assert(!_storageForDiagram.ContainsKey(diagram), "Can't have multiple allocations for a single diagram");
		_storageForDiagram[diagram] = storage;
	}
}

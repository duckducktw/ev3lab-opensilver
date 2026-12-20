using System;
using System.Collections.Generic;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model;

public class Terminal : Element, IStackObject
{
	public const string ReturnTerminalName = "$$RETURN$$";

	public IDataType TerminalType { get; set; }

	internal Node Node { get; private set; }

	internal Wire InputWire { get; set; }

	internal Wire OutputWire { get; set; }

	internal TerminalDirection Direction { get; set; }

	public bool IsInputWired => InputWire != null;

	public bool IsOutputWired
	{
		get
		{
			if (OutputWire != null)
			{
				return OutputWire.OutputTerminals.Count > 0;
			}
			return false;
		}
	}

	internal Terminal(Node node, string name, IEnumerable<Attribute> attributes, IDataType terminalType, TerminalDirection direction)
		: base(null, name, attributes)
	{
		Node = node;
		TerminalType = terminalType;
		Direction = direction;
	}

	public void ConnectTerminal(Terminal connection)
	{
		if (Direction == connection.Direction)
		{
			throw new ArgumentException("Cannot connect terminals of the same direction");
		}
		if (Direction == TerminalDirection.Input)
		{
			ConnectTerminalAsInput(connection);
			return;
		}
		connection.InputWire = OutputWire;
		OutputWire.OutputTerminals.Add(connection);
	}

	public void ConnectTerminalAsInput(Terminal connection)
	{
		if (Direction == TerminalDirection.Output)
		{
			throw new InvalidOperationException("Cannot treat an output terminal as input.");
		}
		InputWire = connection.OutputWire;
		connection.OutputWire.OutputTerminals.Add(this);
	}

	public void LoadOnStack(ILGeneratorWrapper generator)
	{
		if (Direction == TerminalDirection.Input)
		{
			InputWire.LoadOnStack(generator);
			generator.ConvertStackValue(InputWire.InputTerminal.TerminalType, TerminalType);
		}
		else
		{
			OutputWire.LoadOnStack(generator);
		}
	}

	public void LoadReferenceOnStack(ILGeneratorWrapper generator)
	{
		if (Direction == TerminalDirection.Input)
		{
			LogicException.Assert(TerminalType.Equals(InputWire.InputTerminal.TerminalType), "Types must match when loading by reference.");
			InputWire.LoadValueOrReference(generator, isByReference: true);
		}
		else
		{
			OutputWire.LoadValueOrReference(generator, isByReference: true);
		}
	}

	public void StoreFromStack(ILGeneratorWrapper generator)
	{
		if (OutputWire != null)
		{
			OutputWire.StoreFromStack(generator);
			return;
		}
		throw new InvalidOperationException("Cannot store an input terminal.");
	}

	public IDataType GetStackType()
	{
		return TerminalType;
	}
}

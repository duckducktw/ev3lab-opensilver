using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public abstract class BorderNode : Node
{
	public Direction Direction { get; protected set; }

	public Structure ParentStructure => (Structure)ParentNode;

	protected BorderNode(Structure parentStructure)
		: base(parentStructure)
	{
		parentStructure.VerifyArgumentIsNotNull("parentStructure");
		Direction = Direction.Unknown;
		parentStructure.AssociateBorderNode(this);
	}

	protected BorderNode(Structure newParentStructure, BorderNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentStructure, nodeToCopy, copyInfo)
	{
		Direction = nodeToCopy.Direction;
		newParentStructure.AssociateBorderNode(this);
	}

	public static bool IsInput(BorderNode borderNode)
	{
		borderNode.VerifyArgumentIsNotNull("borderNode");
		return borderNode.Direction == Direction.Input;
	}

	public static bool IsOutput(BorderNode borderNode)
	{
		borderNode.VerifyArgumentIsNotNull("borderNode");
		return borderNode.Direction == Direction.Output;
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "This is a logical enforcement of the Diagram type.")]
	internal void AddDiagram(Diagram diagram)
	{
		diagram.VerifyArgumentIsNotNull("diagram");
		Diagram node = ParentStructure.Diagrams[0];
		List<Terminal> list = new List<Terminal>(Terminals);
		foreach (Terminal item in list)
		{
			if (Node.IsTerminalOn(item, node))
			{
				Terminal terminal = CreateTerminal(item.Direction, item.DataType);
				diagram.AssociateTerminal(terminal);
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "BorderNode", Justification = "TODO")]
	protected void CreateStandardTerminals(Direction direction, int numberOfOuterTerminals, int numberOfInnerTerminals, IDataType dataType)
	{
		numberOfOuterTerminals.Verify(numberOfOuterTerminals >= 0, ExceptionGenerator.ArgumentOutOfRange, "numberOfOuterTerminals");
		numberOfInnerTerminals.Verify(numberOfInnerTerminals >= 0, ExceptionGenerator.ArgumentOutOfRange, "numberOfInnerTerminals");
		dataType.VerifyArgumentIsNotNull("dataType");
		if (Terminals.Count != 0)
		{
			throw new MemberAccessException("This method should only be called when the BorderNode does not yet have any terminals.");
		}
		SetStandardDirection(direction);
		for (int i = 0; i < numberOfOuterTerminals; i++)
		{
			Terminal terminal = CreateTerminal(direction, dataType);
			ParentStructure.AssociateTerminal(terminal);
		}
		Direction direction2 = Terminal.InvertDirection(direction);
		for (int j = 0; j < numberOfInnerTerminals; j++)
		{
			foreach (Diagram diagram in ParentStructure.Diagrams)
			{
				Terminal terminal2 = CreateTerminal(direction2, dataType);
				diagram.AssociateTerminal(terminal2);
			}
		}
	}

	public override void Destroy()
	{
		foreach (Terminal terminal in Terminals)
		{
			Node associatedStructureOrDiagram = GetAssociatedStructureOrDiagram(terminal);
			associatedStructureOrDiagram.DisassociateTerminal(terminal);
		}
		ParentStructure.DisassociateBorderNode(this);
		base.Destroy();
	}

	public Node GetAssociatedStructureOrDiagram(Terminal terminal)
	{
		terminal.VerifyArgumentIsNotNull("terminal");
		Structure parentStructure = ParentStructure;
		if (Node.IsTerminalOn(terminal, parentStructure))
		{
			return parentStructure;
		}
		foreach (Diagram diagram in parentStructure.Diagrams)
		{
			if (Node.IsTerminalOn(terminal, diagram))
			{
				return diagram;
			}
		}
		throw new ArgumentException("The supplied terminal was not found on this BorderNode.", "terminal");
	}

	public Terminal GetInnerTerminal(int diagramIndex, int terminalIndex)
	{
		diagramIndex.Verify(diagramIndex < ParentStructure.Diagrams.Count && diagramIndex >= 0, ExceptionGenerator.ArgumentOutOfRange, "diagramIndex");
		terminalIndex.Verify(terminalIndex >= 0, ExceptionGenerator.ArgumentOutOfRange, "terminalIndex");
		return GetTerminalOn(ParentStructure.Diagrams[diagramIndex], terminalIndex);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public int GetNumberOfInnerTerminalsPerDiagram()
	{
		return GetNumberOfTerminalsOn(ParentStructure.Diagrams[0]);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public int GetNumberOfOuterTerminals()
	{
		return GetNumberOfTerminalsOn(ParentStructure);
	}

	public int GetNumberOfTerminalsOn(Node diagramOrStruct)
	{
		diagramOrStruct.Verify(diagramOrStruct is Diagram || diagramOrStruct is Structure, ExceptionGenerator.Argument, "diagramOrStruct");
		return Enumerable.Count(diagramOrStruct.Terminals, (Terminal t) => t.ParentNode == this);
	}

	public Terminal GetOuterTerminal(int terminalIndex)
	{
		return GetTerminalOn(ParentStructure, terminalIndex);
	}

	public Terminal GetTerminalOn(Node diagramOrStruct, int terminalIndex)
	{
		diagramOrStruct.Verify(diagramOrStruct is Diagram || diagramOrStruct is Structure, ExceptionGenerator.Argument, "diagramOrStruct");
		terminalIndex.Verify(terminalIndex >= 0, ExceptionGenerator.ArgumentOutOfRange, "terminalIndex");
		return diagramOrStruct.Terminals.Where((Terminal t) => t.ParentNode == this).ElementAt(terminalIndex);
	}

	public bool IsOuter(Terminal terminal)
	{
		if (terminal.ParentNode != this)
		{
			throw new ArgumentException("Terminal must belong to BorderNode.", "terminal");
		}
		return Node.IsTerminalOn(terminal, ParentStructure);
	}

	protected void SetStandardDirection(Direction direction)
	{
		Direction = direction;
		Direction direction2 = Terminal.InvertDirection(direction);
		foreach (Terminal terminal in Terminals)
		{
			if (IsOuter(terminal))
			{
				terminal.Direction = direction;
			}
			else
			{
				terminal.Direction = direction2;
			}
		}
	}
}

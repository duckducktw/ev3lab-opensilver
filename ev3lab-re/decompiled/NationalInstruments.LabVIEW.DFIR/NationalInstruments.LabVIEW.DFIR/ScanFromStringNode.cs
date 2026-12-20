using System;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class ScanFromStringNode : Node
{
	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public Terminal ErrorInputTerminal { get; private set; }

	public Terminal ErrorOutputTerminal { get; private set; }

	public Terminal FormatStringTerminal { get; private set; }

	public Terminal InputTerminal { get; private set; }

	public override bool IsYielding => false;

	public int NumberOfChunks => Enumerable.Count(Terminals, Terminal.IsInput) - 4;

	public Terminal OutputTerminal { get; private set; }

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	public Terminal ScanOffsetTerminal { get; private set; }

	public Terminal ScanPositionTerminal { get; private set; }

	private ScanFromStringNode(Diagram parentDiagram, int numberOfElements)
		: base(parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		numberOfElements.Verify(numberOfElements > 0, ExceptionGenerator.Argument, "numberOfElementOutputs");
		FormatStringTerminal = CreateTerminal(Direction.Input);
		InputTerminal = CreateTerminal(Direction.Input);
		OutputTerminal = CreateTerminal(Direction.Output);
		ScanPositionTerminal = CreateTerminal(Direction.Input);
		ScanOffsetTerminal = CreateTerminal(Direction.Output);
		ErrorInputTerminal = CreateTerminal(Direction.Input);
		ErrorOutputTerminal = CreateTerminal(Direction.Output);
		for (int i = 0; i < numberOfElements; i++)
		{
			AddElement();
		}
	}

	private ScanFromStringNode(Diagram newParentDiagram, ScanFromStringNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		FormatStringTerminal = Terminals[nodeToCopy.FormatStringTerminal.Index];
		InputTerminal = Terminals[nodeToCopy.InputTerminal.Index];
		OutputTerminal = Terminals[nodeToCopy.OutputTerminal.Index];
		ScanPositionTerminal = Terminals[nodeToCopy.ScanPositionTerminal.Index];
		ScanOffsetTerminal = Terminals[nodeToCopy.ScanOffsetTerminal.Index];
		ErrorInputTerminal = Terminals[nodeToCopy.ErrorInputTerminal.Index];
		ErrorOutputTerminal = Terminals[nodeToCopy.ErrorOutputTerminal.Index];
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new ScanFromStringNode((Diagram)newParentNode, this, copyInfo);
	}

	public bool TrySetNumberOfChunks(int numberOfChunks)
	{
		int numberOfChunks2 = NumberOfChunks;
		if (numberOfChunks == numberOfChunks2)
		{
			return true;
		}
		if (numberOfChunks <= 0)
		{
			return false;
		}
		if (numberOfChunks > numberOfChunks2)
		{
			for (int i = 0; i < numberOfChunks - numberOfChunks2; i++)
			{
				AddElement();
			}
		}
		else
		{
			int num = 0;
			for (int num2 = numberOfChunks2 - 1; num2 >= 0; num2--)
			{
				if (GetElementDefaultValueTerminal(num2).IsConnected)
				{
					num = num2;
					break;
				}
			}
			int val = num + 1;
			int num3 = Math.Max(numberOfChunks, val);
			for (int j = num3; j < numberOfChunks2; j++)
			{
				DeleteElement();
			}
		}
		return numberOfChunks == NumberOfChunks;
	}

	public static ScanFromStringNode Create(Diagram parentDiagram, int numberOfElements)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new ScanFromStringNode(parentDiagram, numberOfElements);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitScanFromStringNode(this);
	}

	private void AddElement()
	{
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Output);
	}

	private void DeleteElement()
	{
		RemoveTerminalAtIndex(Terminals.Last(Terminal.IsOutput).Index);
		RemoveTerminalAtIndex(Terminals.Last(Terminal.IsInput).Index);
	}

	public Terminal GetElementDefaultValueTerminal(int chunk)
	{
		chunk.Verify(chunk >= 0 && chunk < NumberOfChunks, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		return Terminals.Where(Terminal.IsInput).ElementAt(chunk + 4);
	}

	public Terminal GetElementOutputTerminal(int chunk)
	{
		chunk.Verify(chunk >= 0 && chunk < NumberOfChunks, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		return Terminals.Where(Terminal.IsOutput).ElementAt(chunk + 3);
	}
}

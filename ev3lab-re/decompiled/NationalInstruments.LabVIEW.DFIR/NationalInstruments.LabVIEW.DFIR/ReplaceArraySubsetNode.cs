using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class ReplaceArraySubsetNode : Node
{
	private int _numberOfDimensions;

	public Terminal ArrayInTerminal { get; private set; }

	public Terminal ArrayOutTerminal { get; private set; }

	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	private int HighestDimension
	{
		get
		{
			int num = 0;
			for (int i = 0; i < NumberOfChunks; i++)
			{
				for (int j = 0; j < NumberOfDimensions; j++)
				{
					if (GetIndexTerminal(i, j).IsConnected)
					{
						num = Math.Max(num, j);
					}
				}
			}
			return Math.Max(NumberOfValidDimensions, num + 1);
		}
	}

	public override bool IsYielding => false;

	public int NumberOfChunks
	{
		get
		{
			int num = NumberOfDimensions + 1;
			return (Enumerable.Count(Terminals, Terminal.IsInput) - 1) / num;
		}
	}

	public int NumberOfDimensions
	{
		get
		{
			return _numberOfDimensions;
		}
		set
		{
			value.Verify(value >= HighestDimension, ExceptionGenerator.ArgumentOutOfRange, "value");
			if (value == NumberOfDimensions)
			{
				return;
			}
			int numberOfChunks = NumberOfChunks;
			for (int i = 0; i < numberOfChunks; i++)
			{
				int num = 2 + i * (value + 1);
				for (int j = _numberOfDimensions; j < value; j++)
				{
					CreateTerminalAtIndex(Direction.Input, BuiltinDataType.Int32, num + j);
				}
				for (int num2 = _numberOfDimensions - 1; num2 >= value; num2--)
				{
					RemoveTerminalAtIndex(num + num2);
				}
			}
			_numberOfDimensions = value;
		}
	}

	public int NumberOfValidDimensions
	{
		get
		{
			if (!ArrayInTerminal.DataType.IsArray)
			{
				return 1;
			}
			return ArrayInTerminal.DataType.GetArrayRank();
		}
	}

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	private ReplaceArraySubsetNode(Diagram parentDiagram, int numDimensions, int numChunks)
		: base(parentDiagram)
	{
		numChunks.Verify(numChunks > 0, ExceptionGenerator.ArgumentOutOfRange, "numChunks");
		numDimensions.Verify(numDimensions > 0, ExceptionGenerator.ArgumentOutOfRange, "numDimensions");
		_numberOfDimensions = numDimensions;
		ArrayInTerminal = CreateTerminal(Direction.Input);
		ArrayOutTerminal = CreateTerminal(Direction.Output);
		for (int i = 0; i < numChunks; i++)
		{
			AddChunk();
		}
	}

	private ReplaceArraySubsetNode(Diagram newParentDiagram, ReplaceArraySubsetNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		_numberOfDimensions = nodeToCopy._numberOfDimensions;
		ArrayInTerminal = Terminals[nodeToCopy.ArrayInTerminal.Index];
		ArrayOutTerminal = Terminals[nodeToCopy.ArrayOutTerminal.Index];
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new ReplaceArraySubsetNode((Diagram)newParentNode, this, copyInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "num", Justification = "TODO")]
	public static ReplaceArraySubsetNode Create(Diagram parentDiagram, int numDimensions, int numChunks)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new ReplaceArraySubsetNode(parentDiagram, numDimensions, numChunks);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitReplaceArraySubsetNode(this);
	}

	public void AddChunk()
	{
		for (int i = 0; i < NumberOfDimensions; i++)
		{
			CreateTerminal(Direction.Input, BuiltinDataType.Int32);
		}
		CreateTerminal(Direction.Input);
	}

	public Terminal GetElementTerminal(int chunk)
	{
		chunk.Verify(chunk >= 0 && chunk < NumberOfChunks, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		int num = NumberOfDimensions + 1;
		return Terminals.Where(Terminal.IsInput).ElementAt(1 + chunk * num + NumberOfDimensions);
	}

	public Terminal GetIndexTerminal(int chunk, int dimension)
	{
		chunk.Verify(chunk >= 0 && chunk < NumberOfChunks, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		dimension.Verify(dimension >= 0 && dimension < NumberOfDimensions, ExceptionGenerator.ArgumentOutOfRange, "dimension");
		int num = NumberOfDimensions + 1;
		return Terminals.Where(Terminal.IsInput).ElementAt(1 + chunk * num + dimension);
	}

	public void UpdateFromArrayTerminal()
	{
		NumberOfDimensions = HighestDimension;
	}
}

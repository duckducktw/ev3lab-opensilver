using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class ArrayIndexNode : Node
{
	private int _numberOfDimensions;

	public Terminal ArrayInTerminal { get; private set; }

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

	public int NumberOfChunks => (Enumerable.Count(Terminals, Terminal.IsInput) - 1) / NumberOfDimensions;

	public int NumberOfDimensions
	{
		get
		{
			return _numberOfDimensions;
		}
		set
		{
			value.Verify(value >= HighestDimension, ExceptionGenerator.ArgumentOutOfRange, "value");
			if (value == _numberOfDimensions)
			{
				return;
			}
			int numberOfChunks = NumberOfChunks;
			for (int i = 0; i < numberOfChunks; i++)
			{
				int num = 1 + i * (value + 1) + 1;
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

	private ArrayIndexNode(Diagram parentDiagram, int numDimensions, int numberOfChunks)
		: base(parentDiagram)
	{
		numberOfChunks.Verify(numberOfChunks > 0, ExceptionGenerator.ArgumentOutOfRange, "numberOfChunks");
		numDimensions.Verify(numDimensions > 0, ExceptionGenerator.ArgumentOutOfRange, "numDimensions");
		ArrayInTerminal = CreateTerminal(Direction.Input);
		_numberOfDimensions = numDimensions;
		for (int i = 0; i < numberOfChunks; i++)
		{
			AddChunk();
		}
	}

	private ArrayIndexNode(Diagram newParentDiagram, ArrayIndexNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		_numberOfDimensions = nodeToCopy._numberOfDimensions;
		ArrayInTerminal = Terminals[nodeToCopy.ArrayInTerminal.Index];
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new ArrayIndexNode((Diagram)newParentNode, this, copyInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "num", Justification = "TODO")]
	public static ArrayIndexNode Create(Diagram parentDiagram, int numDimensions, int numberOfChunks)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new ArrayIndexNode(parentDiagram, numDimensions, numberOfChunks);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitArrayIndexNode(this);
	}

	public void AddChunk()
	{
		CreateTerminal(Direction.Output);
		for (int i = 0; i < NumberOfDimensions; i++)
		{
			CreateTerminal(Direction.Input, BuiltinDataType.Int32);
		}
	}

	public Terminal GetElementTerminal(int chunk)
	{
		chunk.Verify(chunk >= 0 && chunk < NumberOfChunks, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		return Terminals.Where(Terminal.IsOutput).ElementAt(chunk);
	}

	public Terminal GetIndexTerminal(int chunk, int dimension)
	{
		chunk.Verify(chunk >= 0 && chunk < NumberOfChunks, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		dimension.Verify(dimension >= 0 && dimension < NumberOfDimensions, ExceptionGenerator.ArgumentOutOfRange, "dimension");
		return Terminals.Where(Terminal.IsInput).ElementAt(1 + chunk * NumberOfDimensions + dimension);
	}

	public void UpdateFromArrayTerminal()
	{
		NumberOfDimensions = HighestDimension;
	}
}

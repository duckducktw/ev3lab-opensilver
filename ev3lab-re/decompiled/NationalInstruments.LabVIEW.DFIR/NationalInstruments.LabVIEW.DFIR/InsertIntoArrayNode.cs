using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class InsertIntoArrayNode : Node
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
			for (int i = 0; i < NumberOfDimensions; i++)
			{
				if (GetIndexTerminal(i).IsConnected)
				{
					num = Math.Max(num, i);
				}
			}
			return Math.Max(NumberOfValidDimensions, num + 1);
		}
	}

	public override bool IsYielding => false;

	public int NumberOfDimensions
	{
		get
		{
			return _numberOfDimensions;
		}
		set
		{
			value.Verify(value >= HighestDimension, ExceptionGenerator.ArgumentOutOfRange, "value");
			if (value != _numberOfDimensions)
			{
				int num = 2;
				for (int i = _numberOfDimensions; i < value; i++)
				{
					CreateTerminalAtIndex(Direction.Input, BuiltinDataType.Int32, num + i);
				}
				for (int num2 = _numberOfDimensions - 1; num2 >= value; num2--)
				{
					RemoveTerminalAtIndex(num + num2);
				}
				_numberOfDimensions = value;
			}
		}
	}

	public int NumberOfElements => Enumerable.Count(Terminals, Terminal.IsInput) - NumberOfDimensions - 1;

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

	private InsertIntoArrayNode(Diagram parentDiagram, int numDimensions, int numElements)
		: base(parentDiagram)
	{
		numDimensions.Verify(numDimensions > 0, ExceptionGenerator.ArgumentOutOfRange, "numDimensions");
		numElements.Verify(numElements > 0, ExceptionGenerator.ArgumentOutOfRange, "numElements");
		_numberOfDimensions = numDimensions;
		ArrayInTerminal = CreateTerminal(Direction.Input);
		ArrayOutTerminal = CreateTerminal(Direction.Output);
		for (int i = 0; i < _numberOfDimensions + numElements; i++)
		{
			CreateTerminal(Direction.Input);
		}
	}

	private InsertIntoArrayNode(Diagram newParentDiagram, InsertIntoArrayNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		ArrayInTerminal = Terminals[nodeToCopy.ArrayInTerminal.Index];
		ArrayOutTerminal = Terminals[nodeToCopy.ArrayOutTerminal.Index];
		_numberOfDimensions = nodeToCopy._numberOfDimensions;
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new InsertIntoArrayNode((Diagram)newParentNode, this, copyInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "num", Justification = "TODO")]
	public static InsertIntoArrayNode Create(Diagram parentDiagram, int numDimensions, int numElements)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new InsertIntoArrayNode(parentDiagram, numDimensions, numElements);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitInsertIntoArrayNode(this);
	}

	public Terminal GetElementTerminal(int index)
	{
		index.Verify(index >= 0 && index < NumberOfElements, ExceptionGenerator.ArgumentOutOfRange, "index");
		return Terminals.Where(Terminal.IsInput).ElementAt(1 + NumberOfDimensions + index);
	}

	public Terminal GetIndexTerminal(int index)
	{
		index.Verify(index >= 0 && index < NumberOfDimensions, ExceptionGenerator.ArgumentOutOfRange, "index");
		return Terminals.Where(Terminal.IsInput).ElementAt(1 + index);
	}

	public void UpdateFromArrayTerminal()
	{
		NumberOfDimensions = HighestDimension;
	}
}

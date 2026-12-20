using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class ArraySubsetNode : Node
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
				if (GetIndexTerminal(i).IsConnected || GetLengthTerminal(i).IsConnected)
				{
					num = i;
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
					CreateTerminalAtIndex(Direction.Input, BuiltinDataType.Int32, num + 2 * i);
					CreateTerminalAtIndex(Direction.Input, BuiltinDataType.Int32, num + 2 * i + 1);
				}
				for (int num2 = _numberOfDimensions - 1; num2 >= value; num2--)
				{
					RemoveTerminalAtIndex(num + 2 * num2 + 1);
					RemoveTerminalAtIndex(num + 2 * num2);
				}
				_numberOfDimensions = value;
			}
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

	private ArraySubsetNode(Diagram parentDiagram, int numDimensions)
		: base(parentDiagram)
	{
		numDimensions.Verify(numDimensions > 0, ExceptionGenerator.ArgumentOutOfRange, "numDimensions");
		ArrayInTerminal = CreateTerminal(Direction.Input);
		ArrayOutTerminal = CreateTerminal(Direction.Output);
		NumberOfDimensions = numDimensions;
	}

	private ArraySubsetNode(Diagram newParentDiagram, ArraySubsetNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		_numberOfDimensions = nodeToCopy._numberOfDimensions;
		ArrayInTerminal = Terminals[nodeToCopy.ArrayInTerminal.Index];
		ArrayOutTerminal = Terminals[nodeToCopy.ArrayOutTerminal.Index];
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new ArraySubsetNode((Diagram)newParentNode, this, copyInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "num", Justification = "TODO")]
	public static ArraySubsetNode Create(Diagram parentDiagram, int numDimensions)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new ArraySubsetNode(parentDiagram, numDimensions);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitArraySubsetNode(this);
	}

	public Terminal GetIndexTerminal(int index)
	{
		index.Verify(index >= 0 && index < NumberOfDimensions, ExceptionGenerator.ArgumentOutOfRange, "index");
		return Terminals[2 + 2 * index];
	}

	public Terminal GetLengthTerminal(int index)
	{
		index.Verify(index >= 0 && index < NumberOfDimensions, ExceptionGenerator.ArgumentOutOfRange, "index");
		return Terminals[2 + 2 * index + 1];
	}

	public void UpdateFromArrayTerminal()
	{
		NumberOfDimensions = HighestDimension;
	}
}

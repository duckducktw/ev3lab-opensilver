using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class DeleteFromArrayNode : Node
{
	private int _numberOfDimensions;

	public Terminal ArrayInTerminal { get; private set; }

	public Terminal ArrayOutTerminal { get; private set; }

	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public Terminal DeletedPortionTerminal { get; private set; }

	private int HighestDimension
	{
		get
		{
			int num = 0;
			for (int i = 0; i < NumberOfDimensions; i++)
			{
				if (GetIndexTerminal(i).IsConnected)
				{
					num = i;
				}
			}
			return Math.Max(NumberOfValidDimensions, num + 1);
		}
	}

	public override bool IsYielding => false;

	public Terminal LengthTerminal { get; private set; }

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
				int num = 4;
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

	private DeleteFromArrayNode(Diagram parentDiagram, int numDimensions)
		: base(parentDiagram)
	{
		numDimensions.Verify(numDimensions > 0, ExceptionGenerator.ArgumentOutOfRange, "numDimensions");
		ArrayInTerminal = CreateTerminal(Direction.Input);
		LengthTerminal = CreateTerminal(Direction.Input);
		ArrayOutTerminal = CreateTerminal(Direction.Output);
		DeletedPortionTerminal = CreateTerminal(Direction.Output);
		NumberOfDimensions = numDimensions;
	}

	private DeleteFromArrayNode(Diagram newParentDiagram, DeleteFromArrayNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		ArrayInTerminal = Terminals[nodeToCopy.ArrayInTerminal.Index];
		LengthTerminal = Terminals[nodeToCopy.LengthTerminal.Index];
		ArrayOutTerminal = Terminals[nodeToCopy.ArrayOutTerminal.Index];
		DeletedPortionTerminal = Terminals[nodeToCopy.DeletedPortionTerminal.Index];
		_numberOfDimensions = nodeToCopy.NumberOfDimensions;
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new DeleteFromArrayNode((Diagram)newParentNode, this, copyInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "num", Justification = "TODO")]
	public static DeleteFromArrayNode Create(Diagram parentDiagram, int numDimensions)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new DeleteFromArrayNode(parentDiagram, numDimensions);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitDeleteFromArrayNode(this);
	}

	public Terminal GetIndexTerminal(int dimensionIndex)
	{
		dimensionIndex.Verify(dimensionIndex >= 0 && dimensionIndex < NumberOfDimensions, ExceptionGenerator.ArgumentOutOfRange, "dimensionIndex");
		return Terminals[4 + dimensionIndex];
	}

	public void UpdateFromArrayTerminal()
	{
		NumberOfDimensions = HighestDimension;
	}
}

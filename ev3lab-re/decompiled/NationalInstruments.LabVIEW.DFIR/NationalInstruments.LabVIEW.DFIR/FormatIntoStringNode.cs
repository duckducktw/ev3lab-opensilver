using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class FormatIntoStringNode : Node
{
	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public Terminal ErrorInputTerminal { get; private set; }

	public Terminal ErrorOutputTerminal { get; private set; }

	public Terminal FormatStringTerminal { get; private set; }

	public Terminal InputTerminal { get; private set; }

	public override bool IsYielding => false;

	public int NumberOfChunks => Enumerable.Count(Terminals, Terminal.IsInput) - 3;

	public Terminal OutputTerminal { get; private set; }

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	private FormatIntoStringNode(Diagram parentDiagram, int numberOfElementInputs)
		: base(parentDiagram)
	{
		numberOfElementInputs.Verify(numberOfElementInputs > 0, ExceptionGenerator.Argument, "numberOfElementInputs");
		FormatStringTerminal = CreateTerminal(Direction.Input, BuiltinDataType.String);
		InputTerminal = CreateTerminal(Direction.Input, BuiltinDataType.String);
		OutputTerminal = CreateTerminal(Direction.Output, BuiltinDataType.String);
		ErrorInputTerminal = CreateTerminal(Direction.Input);
		ErrorOutputTerminal = CreateTerminal(Direction.Output);
		for (int i = 0; i < numberOfElementInputs; i++)
		{
			AddElement();
		}
	}

	private FormatIntoStringNode(Diagram newParentDiagram, FormatIntoStringNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		FormatStringTerminal = Terminals[nodeToCopy.FormatStringTerminal.Index];
		InputTerminal = Terminals[nodeToCopy.InputTerminal.Index];
		OutputTerminal = Terminals[nodeToCopy.OutputTerminal.Index];
		ErrorInputTerminal = Terminals[nodeToCopy.ErrorInputTerminal.Index];
		ErrorOutputTerminal = Terminals[nodeToCopy.ErrorOutputTerminal.Index];
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new FormatIntoStringNode((Diagram)newParentNode, this, copyInfo);
	}

	public static FormatIntoStringNode Create(Diagram parentDiagram, int numberOfElementInputs)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new FormatIntoStringNode(parentDiagram, numberOfElementInputs);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitFormatIntoStringNode(this);
	}

	private void AddElement()
	{
		CreateTerminal(Direction.Input);
	}

	public Terminal GetElementInputTerminal(int chunk)
	{
		chunk.Verify(chunk >= 0 && chunk < NumberOfChunks, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		return Terminals.Where(Terminal.IsInput).ElementAt(3 + chunk);
	}
}

using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class ConcatenateNode : Node
{
	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public override bool IsYielding => false;

	public int NumberOfInputs => Enumerable.Count(Terminals, Terminal.IsInput);

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	public Terminal StringOutTerminal { get; private set; }

	private ConcatenateNode(Diagram parentDiagram, int numberOfInputs)
		: base(parentDiagram)
	{
		numberOfInputs.Verify(numberOfInputs > 0, ExceptionGenerator.Argument, "numberOfInputs");
		StringOutTerminal = CreateTerminal(Direction.Output);
		for (int i = 0; i < numberOfInputs; i++)
		{
			CreateTerminal(Direction.Input);
		}
	}

	private ConcatenateNode(Diagram newParentDiagram, ConcatenateNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		StringOutTerminal = Terminals[nodeToCopy.StringOutTerminal.Index];
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new ConcatenateNode((Diagram)newParentNode, this, copyInfo);
	}

	public static ConcatenateNode Create(Diagram parentDiagram, int numberOfInputs)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new ConcatenateNode(parentDiagram, numberOfInputs);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitConcatenateNode(this);
	}

	public Terminal GetInputTerminal(int index)
	{
		index.Verify(index >= 0 && index < NumberOfInputs, ExceptionGenerator.ArgumentOutOfRange, "index");
		return Terminals.Where(Terminal.IsInput).ElementAt(index);
	}
}

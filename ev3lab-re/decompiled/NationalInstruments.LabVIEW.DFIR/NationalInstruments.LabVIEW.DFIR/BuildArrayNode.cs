using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class BuildArrayNode : Node
{
	public Terminal ArrayOutTerminal { get; private set; }

	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public bool ConcatenateInputs { get; set; }

	public override bool IsYielding => false;

	public int NumberOfInputs => Enumerable.Count(Terminals, Terminal.IsInput);

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	private BuildArrayNode(Diagram parentDiagram, int numberOfInputs, bool concatenateInputs)
		: base(parentDiagram)
	{
		numberOfInputs.Verify(numberOfInputs > 0, ExceptionGenerator.ArgumentOutOfRange, "numberOfInputs");
		ArrayOutTerminal = CreateTerminal(Direction.Output);
		for (int i = 0; i < numberOfInputs; i++)
		{
			CreateTerminal(Direction.Input);
		}
		ConcatenateInputs = concatenateInputs;
	}

	private BuildArrayNode(Diagram newParentDiagram, BuildArrayNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		ArrayOutTerminal = Terminals[nodeToCopy.ArrayOutTerminal.Index];
		ConcatenateInputs = nodeToCopy.ConcatenateInputs;
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new BuildArrayNode((Diagram)newParentNode, this, copyInfo);
	}

	public static BuildArrayNode Create(Diagram parentDiagram, int numberOfInputs, bool concatenateInputs)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new BuildArrayNode(parentDiagram, numberOfInputs, concatenateInputs);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitBuildArrayNode(this);
	}

	public Terminal GetInputTerminal(int index)
	{
		index.Verify(index >= 0 && index < NumberOfInputs, ExceptionGenerator.ArgumentOutOfRange, "index");
		return Terminals.Where(Terminal.IsInput).ElementAt(index);
	}
}

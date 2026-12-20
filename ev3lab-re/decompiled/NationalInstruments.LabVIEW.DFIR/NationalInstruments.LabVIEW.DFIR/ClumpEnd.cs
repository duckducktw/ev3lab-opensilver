namespace NationalInstruments.LabVIEW.DFIR;

public sealed class ClumpEnd : Node
{
	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public override bool IsYielding => false;

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	private ClumpEnd(Diagram parentDiagram)
		: base(parentDiagram)
	{
	}

	private ClumpEnd(Diagram newParentDiagram, ClumpEnd nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new ClumpEnd((Diagram)newParentNode, this, copyInfo);
	}

	public static ClumpEnd Create(Diagram parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new ClumpEnd(parentDiagram);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitClumpEnd(this);
	}
}

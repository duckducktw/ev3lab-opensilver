namespace NationalInstruments.LabVIEW.DFIR;

public sealed class ClumpStart : Node
{
	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public override bool IsYielding => false;

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	private ClumpStart(Diagram parentDiagram)
		: base(parentDiagram)
	{
	}

	private ClumpStart(Diagram newParentDiagram, ClumpStart nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new ClumpStart((Diagram)newParentNode, this, copyInfo);
	}

	public static ClumpStart Create(Diagram parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new ClumpStart(parentDiagram);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitClumpStart(this);
	}
}

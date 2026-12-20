namespace NationalInstruments.LabVIEW.DFIR;

public sealed class WhileLoop : Loop
{
	public override bool CausesRuntimeSideEffects => true;

	public override bool IsYielding => true;

	private WhileLoop(Diagram parentDiagram, LoopConditionType condition)
		: base(parentDiagram, condition)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
	}

	private WhileLoop(Diagram newParentDiagram, WhileLoop nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		WhileLoop whileLoop = new WhileLoop((Diagram)newParentNode, this, copyInfo);
		whileLoop.CloneDiagrams(this, copyInfo);
		whileLoop.CloneBorderNodes(this, copyInfo);
		whileLoop.CopyContents(this, copyInfo);
		return whileLoop;
	}

	public static WhileLoop Create(Diagram parentDiagram, LoopConditionType condition)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new WhileLoop(parentDiagram, condition);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitWhileLoop(this);
	}
}

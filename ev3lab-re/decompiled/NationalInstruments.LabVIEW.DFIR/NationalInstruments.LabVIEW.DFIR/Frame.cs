namespace NationalInstruments.LabVIEW.DFIR;

public class Frame : Structure
{
	public Diagram Diagram => Diagrams[0];

	public override bool IsYielding => false;

	protected Frame(Diagram parentDiagram)
		: base(parentDiagram)
	{
	}

	protected Frame(Diagram newParentDiagram, Frame nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		Frame frame = new Frame((Diagram)newParentNode, this, copyInfo);
		frame.CloneDiagrams(this, copyInfo);
		frame.CloneBorderNodes(this, copyInfo);
		frame.CopyContents(this, copyInfo);
		return frame;
	}

	public static Frame Create(Diagram parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new Frame(parentDiagram);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitFrame(this);
	}
}

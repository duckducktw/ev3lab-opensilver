using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class ForLoop : Loop
{
	public override bool IsYielding => true;

	public LoopMax LoopMax { get; private set; }

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.Labview.DFIR.LoopMax", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.LabVIEW.DFIR.LoopMax", Justification = "TODO")]
	private ForLoop(Diagram parentDiagram, LoopConditionType condition)
		: base(parentDiagram, condition)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		new LoopMax(this);
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.LabVIEW.DFIR.LoopMax", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.Labview.DFIR.LoopMax", Justification = "TODO")]
	private ForLoop(Diagram parentDiagram)
		: base(parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		new LoopMax(this);
	}

	private ForLoop(Diagram newParentDiagram, ForLoop nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		ForLoop forLoop = new ForLoop((Diagram)newParentNode, this, copyInfo);
		forLoop.CloneDiagrams(this, copyInfo);
		forLoop.CloneBorderNodes(this, copyInfo);
		forLoop.CopyContents(this, copyInfo);
		return forLoop;
	}

	public static ForLoop Create(Diagram parentDiagram, LoopConditionType condition)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new ForLoop(parentDiagram, condition);
	}

	public static ForLoop Create(Diagram parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new ForLoop(parentDiagram);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitForLoop(this);
	}

	internal void AssociateLoopMax(LoopMax loopMax)
	{
		loopMax.VerifyArgumentIsNotNull("loopMax");
		LoopMax = loopMax;
	}
}

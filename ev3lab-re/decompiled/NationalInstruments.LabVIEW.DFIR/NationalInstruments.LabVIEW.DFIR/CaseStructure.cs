using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class CaseStructure : Structure
{
	public override bool IsYielding => false;

	public CaseSelector Selector { get; private set; }

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.LabVIEW.DFIR.CaseSelector", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.Labview.DFIR.CaseSelector", Justification = "TODO")]
	private CaseStructure(Diagram parentDiagram)
		: base(parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		new CaseSelector(this);
	}

	private CaseStructure(Diagram newParentDiagram, CaseStructure nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		CaseStructure caseStructure = new CaseStructure((Diagram)newParentNode, this, copyInfo);
		caseStructure.CloneDiagrams(this, copyInfo);
		caseStructure.CloneBorderNodes(this, copyInfo);
		caseStructure.CopyContents(this, copyInfo);
		return caseStructure;
	}

	public static CaseStructure Create(Diagram parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new CaseStructure(parentDiagram);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitCaseStructure(this);
	}

	internal void AssociateCaseSelector(CaseSelector caseSelector)
	{
		caseSelector.VerifyArgumentIsNotNull("caseSelector");
		Selector = caseSelector;
	}

	public new Diagram CreateDiagram()
	{
		return base.CreateDiagram();
	}
}

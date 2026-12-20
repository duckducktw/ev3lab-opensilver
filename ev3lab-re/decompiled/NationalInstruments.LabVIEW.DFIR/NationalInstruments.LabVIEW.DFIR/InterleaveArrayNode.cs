using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class InterleaveArrayNode : Node
{
	public Terminal ArrayOutTerminal { get; private set; }

	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public override bool IsYielding => false;

	public int NumberOfInputs => Enumerable.Count(Terminals, Terminal.IsInput);

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	private InterleaveArrayNode(Diagram parentDiagram, int numInputs)
		: base(parentDiagram)
	{
		numInputs.Verify(numInputs > 0, ExceptionGenerator.ArgumentOutOfRange, "numInputs");
		ArrayOutTerminal = CreateTerminal(Direction.Output);
		for (int i = 0; i < numInputs; i++)
		{
			CreateTerminal(Direction.Input);
		}
	}

	private InterleaveArrayNode(Diagram newParentDiagram, InterleaveArrayNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		ArrayOutTerminal = Terminals[nodeToCopy.ArrayOutTerminal.Index];
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new InterleaveArrayNode((Diagram)newParentNode, this, copyInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "num", Justification = "TODO")]
	public static InterleaveArrayNode Create(Diagram parentDiagram, int numInputs)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new InterleaveArrayNode(parentDiagram, numInputs);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitInterleaveArrayNode(this);
	}

	public Terminal GetInputTerminal(int index)
	{
		index.Verify(index >= 0 && index < NumberOfInputs, ExceptionGenerator.ArgumentOutOfRange, "index");
		return Terminals.Where(Terminal.IsInput).ElementAt(index);
	}
}

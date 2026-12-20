using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class ReshapeArrayNode : Node
{
	public Terminal ArrayInTerminal { get; private set; }

	public Terminal ArrayOutTerminal { get; private set; }

	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public override bool IsYielding => false;

	public int NumberOfDimensions => Enumerable.Count(Terminals, Terminal.IsInput) - 1;

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	private ReshapeArrayNode(Diagram parentDiagram, int numInputs)
		: base(parentDiagram)
	{
		numInputs.Verify(numInputs > 0, ExceptionGenerator.ArgumentOutOfRange, "numInputs");
		ArrayInTerminal = CreateTerminal(Direction.Input);
		ArrayOutTerminal = CreateTerminal(Direction.Output);
		for (int i = 0; i < numInputs; i++)
		{
			CreateTerminal(Direction.Input);
		}
	}

	private ReshapeArrayNode(Diagram newParentDiagram, ReshapeArrayNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		ArrayInTerminal = Terminals[nodeToCopy.ArrayInTerminal.Index];
		ArrayOutTerminal = Terminals[nodeToCopy.ArrayOutTerminal.Index];
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new ReshapeArrayNode((Diagram)newParentNode, this, copyInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "num", Justification = "TODO")]
	public static ReshapeArrayNode Create(Diagram parentDiagram, int numInputs)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new ReshapeArrayNode(parentDiagram, numInputs);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitReshapeArrayNode(this);
	}

	public Terminal GetDimensionTerminal(int index)
	{
		index.Verify(index >= 0 && index < NumberOfDimensions, ExceptionGenerator.ArgumentOutOfRange, "index");
		return Terminals.Where(Terminal.IsInput).ElementAt(1 + index);
	}
}

using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class InitializeArrayNode : Node
{
	public Terminal ArrayOutTerminal { get; private set; }

	public Terminal ElementTerminal { get; private set; }

	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public override bool IsYielding => false;

	public int NumberOfDimensions => Enumerable.Count(Terminals, Terminal.IsInput) - 1;

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	private InitializeArrayNode(Diagram parentDiagram, int numDimensions)
		: base(parentDiagram)
	{
		numDimensions.Verify(numDimensions > 0, ExceptionGenerator.ArgumentOutOfRange, "numDimensions");
		ElementTerminal = CreateTerminal(Direction.Input);
		ArrayOutTerminal = CreateTerminal(Direction.Output);
		for (int i = 0; i < numDimensions; i++)
		{
			CreateTerminal(Direction.Input);
		}
	}

	private InitializeArrayNode(Diagram newParentDiagram, InitializeArrayNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		ElementTerminal = Terminals[nodeToCopy.ElementTerminal.Index];
		ArrayOutTerminal = Terminals[nodeToCopy.ArrayOutTerminal.Index];
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new InitializeArrayNode((Diagram)newParentNode, this, copyInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "num", Justification = "TODO")]
	public static InitializeArrayNode Create(Diagram parentDiagram, int numDimensions)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new InitializeArrayNode(parentDiagram, numDimensions);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitInitializeArrayNode(this);
	}

	public Terminal GetDimensionTerminal(int index)
	{
		index.Verify(index >= 0 && index < NumberOfDimensions, ExceptionGenerator.ArgumentOutOfRange, "index");
		return Terminals.Where(Terminal.IsInput).ElementAt(index + 1);
	}
}

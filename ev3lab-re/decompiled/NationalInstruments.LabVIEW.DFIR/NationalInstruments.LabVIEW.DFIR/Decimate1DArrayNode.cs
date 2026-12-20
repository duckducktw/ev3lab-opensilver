using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class Decimate1DArrayNode : Node
{
	public Terminal ArrayInTerminal { get; private set; }

	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public override bool IsYielding => false;

	public int NumberOfOutputs => Enumerable.Count(Terminals, Terminal.IsOutput);

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	private Decimate1DArrayNode(Diagram parentDiagram, int numOutputs)
		: base(parentDiagram)
	{
		numOutputs.Verify(numOutputs > 0, ExceptionGenerator.ArgumentOutOfRange, "numOutputs");
		ArrayInTerminal = CreateTerminal(Direction.Input);
		for (int i = 0; i < numOutputs; i++)
		{
			CreateTerminal(Direction.Output);
		}
	}

	private Decimate1DArrayNode(Diagram newParentDiagram, Decimate1DArrayNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		ArrayInTerminal = Terminals[nodeToCopy.ArrayInTerminal.Index];
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new Decimate1DArrayNode((Diagram)newParentNode, this, copyInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "num", Justification = "TODO")]
	public static Decimate1DArrayNode Create(Diagram parentDiagram, int numOutputs)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new Decimate1DArrayNode(parentDiagram, numOutputs);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitDecimate1DArrayNode(this);
	}

	public Terminal GetOutputTerminal(int index)
	{
		index.Verify(index >= 0 && index < NumberOfOutputs, ExceptionGenerator.ArgumentOutOfRange, "index");
		return Terminals.Where(Terminal.IsOutput).ElementAt(index);
	}
}

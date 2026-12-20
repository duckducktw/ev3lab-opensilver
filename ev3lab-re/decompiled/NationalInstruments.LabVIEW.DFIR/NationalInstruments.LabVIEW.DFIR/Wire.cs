using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class Wire : Node
{
	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public override bool IsYielding => false;

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	public IEnumerable<Terminal> SinkTerminals => Terminals.Where(Terminal.IsOutput);

	public Terminal SourceTerminal => Terminals.Single(Terminal.IsInput);

	private Wire(Diagram parentDiagram, IList<Terminal> terminals)
		: base(parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		terminals.VerifyArgumentIsNotNull("terminals");
		foreach (Terminal terminal2 in terminals)
		{
			Terminal terminal = CreateTerminal(Terminal.InvertDirection(terminal2.Direction), terminal2.DataType);
			terminal.ConnectTo(terminal2);
		}
	}

	private Wire(Diagram newParentDiagram, Wire nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new Wire((Diagram)newParentNode, this, copyInfo);
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public static Wire Create(Diagram parentDiagram, List<Terminal> terminals)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new Wire(parentDiagram, terminals);
	}

	public static Wire Create(Diagram parentDiagram, params Terminal[] terminalArray)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new Wire(parentDiagram, terminalArray);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitWire(this);
	}

	public Terminal CreateBranch()
	{
		return CreateTerminal(Direction.Output);
	}

	public void DestroyOutput(Terminal outputTerminal)
	{
		outputTerminal.VerifyArgumentIsNotNull("outputTerminal");
		if (outputTerminal.IsConnected || !Terminal.IsOutput(outputTerminal))
		{
			throw new InvalidOperationException("Cannot remove connected/non-output Wire terminal.");
		}
		if (outputTerminal.ParentNode != this)
		{
			throw new InvalidOperationException("Terminal to be deleted belongs to some other wire.");
		}
		RemoveTerminalAtIndex(outputTerminal.Index);
	}

	public new void ReorderTerminals(IList<Terminal> reorderedTerminals)
	{
		base.ReorderTerminals(reorderedTerminals);
	}
}

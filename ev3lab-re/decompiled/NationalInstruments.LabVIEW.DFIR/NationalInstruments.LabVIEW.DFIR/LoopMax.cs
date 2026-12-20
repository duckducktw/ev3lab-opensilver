using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class LoopMax : BorderNode
{
	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public override bool IsYielding => false;

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	internal LoopMax(ForLoop parentForLoop)
		: base(parentForLoop)
	{
		parentForLoop.VerifyArgumentIsNotNull("parentForLoop");
		CreateStandardTerminals(Direction.Input, 1, 1, BuiltinDataType.UInt32);
		parentForLoop.AssociateLoopMax(this);
	}

	private LoopMax(ForLoop newParentForLoop, LoopMax nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentForLoop, nodeToCopy, copyInfo)
	{
		newParentForLoop.AssociateLoopMax(this);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new LoopMax((ForLoop)newParentNode, this, copyInfo);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitLoopMax(this);
	}
}

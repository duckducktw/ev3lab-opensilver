using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class LoopIndex : BorderNode
{
	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public override bool IsYielding => false;

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	internal LoopIndex(Loop parentLoop)
		: base(parentLoop)
	{
		parentLoop.VerifyArgumentIsNotNull("parentLoop");
		CreateStandardTerminals(Direction.Input, 0, 1, BuiltinDataType.Int32);
		parentLoop.AssociateLoopIndex(this);
	}

	private LoopIndex(Loop newParentLoop, LoopIndex nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentLoop, nodeToCopy, copyInfo)
	{
		newParentLoop.AssociateLoopIndex(this);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new LoopIndex((Loop)newParentNode, this, copyInfo);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitLoopIndex(this);
	}
}

using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class LoopCondition : BorderNode
{
	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public LoopConditionType Condition { get; set; }

	public override bool IsYielding => false;

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	internal LoopCondition(Loop parentLoop, LoopConditionType conditionType)
		: base(parentLoop)
	{
		parentLoop.VerifyArgumentIsNotNull("parentLoop");
		Condition = conditionType;
		CreateStandardTerminals(Direction.Output, 0, 1, BuiltinDataType.Boolean);
		parentLoop.AssociateLoopCondition(this);
	}

	private LoopCondition(Loop newParenLoop, LoopCondition nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParenLoop, nodeToCopy, copyInfo)
	{
		Condition = nodeToCopy.Condition;
		newParenLoop.AssociateLoopCondition(this);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new LoopCondition((Loop)newParentNode, this, copyInfo);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitLoopCondition(this);
	}
}

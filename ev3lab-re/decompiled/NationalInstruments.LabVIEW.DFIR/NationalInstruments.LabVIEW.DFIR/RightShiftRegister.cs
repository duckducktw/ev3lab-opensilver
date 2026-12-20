using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class RightShiftRegister : BorderNode
{
	public LeftShiftRegister AssociatedLeftShiftRegister { get; internal set; }

	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public override bool IsYielding => false;

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	internal RightShiftRegister(Loop parentLoop, IDataType dataType)
		: base(parentLoop)
	{
		dataType.VerifyArgumentIsNotNull("dataType");
		CreateStandardTerminals(Direction.Output, 1, 1, dataType);
	}

	private RightShiftRegister(Loop newParentLoop, RightShiftRegister nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentLoop, nodeToCopy, copyInfo)
	{
		if (copyInfo.TryGetMappingFor(nodeToCopy.AssociatedLeftShiftRegister, out var newNode))
		{
			AssociatedLeftShiftRegister = (LeftShiftRegister)newNode;
			AssociatedLeftShiftRegister.AssociatedRightShiftRegister = this;
		}
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new RightShiftRegister((Loop)newParentNode, this, copyInfo);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitRightShiftRegister(this);
	}

	public void SetDataType(IDataType dataType)
	{
		dataType.VerifyArgumentIsNotNull("dataType");
		SetAllDataTypes(dataType);
	}
}

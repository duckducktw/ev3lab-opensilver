using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class LeftShiftRegister : BorderNode
{
	public RightShiftRegister AssociatedRightShiftRegister { get; internal set; }

	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public int HistoryDepth => Terminals.Count / 2;

	public bool IsInitialized => GetOuterTerminal(0).IsConnected;

	public override bool IsYielding => false;

	public override bool ReliesOnRuntimeState => true;

	public override bool ReliesOnVIInvariantState => false;

	internal LeftShiftRegister(Loop parentLoop, IDataType dataType, int historyDepth)
		: base(parentLoop)
	{
		parentLoop.VerifyArgumentIsNotNull("parentLoop");
		dataType.VerifyArgumentIsNotNull("dataType");
		historyDepth.Verify(historyDepth > 0, ExceptionGenerator.Argument, "historyDepth");
		CreateStandardTerminals(Direction.Input, historyDepth, historyDepth, dataType);
		parentLoop.AssociateLeftShiftRegister(this);
	}

	private LeftShiftRegister(Loop newParentLoop, LeftShiftRegister nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentLoop, nodeToCopy, copyInfo)
	{
		if (copyInfo.TryGetMappingFor(nodeToCopy.AssociatedRightShiftRegister, out var newNode))
		{
			AssociatedRightShiftRegister = (RightShiftRegister)newNode;
			AssociatedRightShiftRegister.AssociatedLeftShiftRegister = this;
		}
		newParentLoop.AssociateLeftShiftRegister(this);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new LeftShiftRegister((Loop)newParentNode, this, copyInfo);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitLeftShiftRegister(this);
	}

	public void SetDataType(IDataType dataType)
	{
		dataType.VerifyArgumentIsNotNull("dataType");
		SetAllDataTypes(dataType);
	}
}

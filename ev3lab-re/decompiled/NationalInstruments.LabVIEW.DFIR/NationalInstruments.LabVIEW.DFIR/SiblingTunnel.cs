using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class SiblingTunnel : Tunnel
{
	public override bool IsYielding => false;

	public SiblingTunnel Sibling { get; internal set; }

	internal SiblingTunnel(FlatSequenceFrame parentFrame, Direction direction, TunnelIndexingMode indexingMode, IDataType outerType, IDataType innerType)
		: base(parentFrame, direction, indexingMode, outerType, innerType)
	{
		parentFrame.VerifyArgumentIsNotNull("parentFrame");
		parentFrame.AssociateSiblingTunnel(this);
	}

	private SiblingTunnel(FlatSequenceFrame newParentFrame, SiblingTunnel nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentFrame, nodeToCopy, copyInfo)
	{
		newParentFrame.AssociateSiblingTunnel(this);
		if (nodeToCopy.Sibling != null && copyInfo.TryGetMappingFor(nodeToCopy.Sibling, out var newNode))
		{
			Sibling = (SiblingTunnel)newNode;
			Sibling.Sibling = this;
		}
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new SiblingTunnel((FlatSequenceFrame)newParentNode, this, copyInfo);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitSiblingTunnel(this);
	}
}

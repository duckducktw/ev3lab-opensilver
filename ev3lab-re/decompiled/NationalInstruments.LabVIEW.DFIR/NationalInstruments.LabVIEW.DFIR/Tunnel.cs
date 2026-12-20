using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class Tunnel : BorderNode
{
	public override bool CausesRuntimeSideEffects => false;

	public override bool CausesVIInvariantSideEffects => false;

	public TunnelIndexingMode IndexingMode { get; set; }

	public bool IsAutoIndexed
	{
		get
		{
			return IndexingMode == TunnelIndexingMode.Indexing;
		}
		set
		{
			if (value)
			{
				IndexingMode = TunnelIndexingMode.Indexing;
			}
			else
			{
				IndexingMode = TunnelIndexingMode.NonIndexing;
			}
		}
	}

	public override bool IsYielding => false;

	public override bool ReliesOnRuntimeState => false;

	public override bool ReliesOnVIInvariantState => false;

	internal Tunnel(Structure parentStructure, Direction direction, TunnelIndexingMode indexingMode, IDataType outerType, IDataType innerType)
		: base(parentStructure)
	{
		parentStructure.VerifyArgumentIsNotNull("parentStructure");
		outerType.VerifyArgumentIsNotNull("outerType");
		innerType.VerifyArgumentIsNotNull("innerType");
		IndexingMode = indexingMode;
		CreateStandardTerminals(direction, 1, 1, outerType);
		parentStructure.AssociateTunnel(this);
		for (int i = 0; i < parentStructure.Diagrams.Count; i++)
		{
			GetInnerTerminal(i, 0).DataType = innerType;
		}
	}

	protected Tunnel(Structure newParentStructure, Tunnel nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentStructure, nodeToCopy, copyInfo)
	{
		IndexingMode = nodeToCopy.IndexingMode;
		newParentStructure.AssociateTunnel(this);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new Tunnel((Structure)newParentNode, this, copyInfo);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitTunnel(this);
	}

	public override void Destroy()
	{
		ParentStructure.DisassociateTunnel(this);
		base.Destroy();
	}

	public void SetDirection(Direction direction)
	{
		SetStandardDirection(direction);
	}
}

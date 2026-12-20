using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class FlatSequenceFrame : Frame
{
	private List<SiblingTunnel> _siblingTunnels;

	public override bool IsYielding => false;

	public FlatSequenceFrame NextFrame { get; private set; }

	public FlatSequenceFrame PreviousFrame { get; private set; }

	public ReadOnlyCollection<SiblingTunnel> SiblingTunnels => _siblingTunnels.AsReadOnly();

	private FlatSequenceFrame(Diagram parentDiagram, FlatSequenceFrame previous)
		: base(parentDiagram)
	{
		_siblingTunnels = new List<SiblingTunnel>();
		if (previous == null)
		{
			PreviousFrame = null;
			NextFrame = null;
			return;
		}
		NextFrame = previous.NextFrame;
		if (NextFrame != null)
		{
			NextFrame.PreviousFrame = this;
		}
		PreviousFrame = previous;
		previous.NextFrame = this;
	}

	private FlatSequenceFrame(Diagram newParentDiagram, FlatSequenceFrame nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		_siblingTunnels = new List<SiblingTunnel>(nodeToCopy.SiblingTunnels.Count);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		FlatSequenceFrame flatSequenceFrame = new FlatSequenceFrame((Diagram)newParentNode, this, copyInfo);
		if (PreviousFrame != null && copyInfo.TryGetMappingFor(PreviousFrame, out var newNode))
		{
			flatSequenceFrame.PreviousFrame = (FlatSequenceFrame)newNode;
			flatSequenceFrame.PreviousFrame.NextFrame = flatSequenceFrame;
		}
		if (NextFrame != null && copyInfo.TryGetMappingFor(NextFrame, out newNode))
		{
			flatSequenceFrame.NextFrame = (FlatSequenceFrame)newNode;
			flatSequenceFrame.NextFrame.PreviousFrame = flatSequenceFrame;
		}
		flatSequenceFrame.CloneDiagrams(this, copyInfo);
		flatSequenceFrame.CloneBorderNodes(this, copyInfo);
		flatSequenceFrame.CopyContents(this, copyInfo);
		return flatSequenceFrame;
	}

	public new static FlatSequenceFrame Create(Diagram parentDiagram)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new FlatSequenceFrame(parentDiagram, null);
	}

	public static FlatSequenceFrame Create(Diagram parentDiagram, FlatSequenceFrame previous)
	{
		parentDiagram.VerifyArgumentIsNotNull("parentDiagram");
		return new FlatSequenceFrame(parentDiagram, previous);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitFlatSequenceFrame(this);
	}

	internal void AssociateSiblingTunnel(SiblingTunnel siblingTunnel)
	{
		siblingTunnel.VerifyArgumentIsNotNull("siblingTunnel");
		_siblingTunnels.Add(siblingTunnel);
	}

	public SiblingTunnel CreateSiblingTunnels(Direction direction, TunnelIndexingMode indexingMode, IDataType primaryType, IDataType secondaryType)
	{
		primaryType.VerifyArgumentIsNotNull("primaryType");
		secondaryType.VerifyArgumentIsNotNull("secondaryType");
		FlatSequenceFrame parentFrame;
		if (direction == Direction.Input)
		{
			direction.Verify(PreviousFrame != null, ExceptionGenerator.Argument, "direction", "To create an input sibling tunnel, there must be a previous frame.");
			parentFrame = PreviousFrame;
		}
		else
		{
			direction.Verify(NextFrame != null, ExceptionGenerator.Argument, "direction", "To create an output sibling tunnel, there must be a next frame.");
			parentFrame = NextFrame;
		}
		SiblingTunnel siblingTunnel = new SiblingTunnel(parentFrame, Terminal.InvertDirection(direction), indexingMode, secondaryType, secondaryType);
		SiblingTunnel siblingTunnel2 = (siblingTunnel.Sibling = new SiblingTunnel(this, direction, indexingMode, primaryType, primaryType));
		siblingTunnel2.Sibling = siblingTunnel;
		return siblingTunnel2;
	}
}

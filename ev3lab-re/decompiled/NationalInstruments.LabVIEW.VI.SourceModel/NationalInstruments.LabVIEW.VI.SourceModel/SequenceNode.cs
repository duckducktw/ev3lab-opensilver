using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class SequenceNode : Node, IStructureBuiltIn, IHaveSequenceTerminalMaster
{
	private StructureBuiltInHelper _structureBuiltInHelper;

	public override bool CanDelete => StructureBuiltInHelper.CanDelete;

	public override bool Reparentable => StructureBuiltInHelper.Reparentable;

	public StructureBuiltInHelper StructureBuiltInHelper => _structureBuiltInHelper;

	public bool DoHandleNestedDiagramBoundsChangeVertical
	{
		get
		{
			if (!(StructureBuiltInHelper.Structure is ConfigurableFlatCaseStructure))
			{
				return false;
			}
			return true;
		}
	}

	public bool DoHandleNestedDiagramBoundsChangeHorizontal => false;

	public bool DoHandleOverlappingStructures => false;

	public bool DoHandleViewElement => false;

	public bool DoVerticalAdjustmentForStructureResize => false;

	public bool DoHorizontalAdjustmentForStructureResize => false;

	public NodeTerminal SequenceTerminal => (NodeTerminal)Terminals.FirstOrDefault();

	public Direction Direction => SequenceTerminal?.Direction ?? Direction.Unknown;

	public ConfigurableCaseStructure ConfigurableCaseStructure => StructureBuiltInHelper.Structure as ConfigurableCaseStructure;

	public ConfigurableCaseDiagram ConfigurableCaseDiagram => Diagram as ConfigurableCaseDiagram;

	public NodeTerminal MasterSequenceTerminal => ((ISlaveSequenceTerminals)StructureBuiltInHelper.Structure).GetMasterSequenceTerminal(this);

	public SequenceNode()
	{
		_structureBuiltInHelper = new StructureBuiltInHelper(this);
		Width = 14.0;
		Height = 14.0;
	}

	public SequenceNode(Direction direction)
		: this()
	{
		CreateTerminalWithDirection(direction);
	}

	public override void EnsureView()
	{
		base.EnsureView();
		StructureBuiltInHelper.EnsureViewVertical();
	}

	private void CreateTerminalWithDirection(Direction direction)
	{
		switch (direction)
		{
		case Direction.Output:
		{
			TerminalGeometry geometry2 = new TerminalGeometry(0.0, 0.0, Width, Height, 1.0, 0.5);
			Terminals.Add(new NodeTerminal(Direction.Output, X3SequenceWireDataType.DataType, "Output", "Output", geometry2));
			break;
		}
		case Direction.Input:
		{
			TerminalGeometry geometry = new TerminalGeometry(0.0, 0.0, Width, Height, 0.0, 0.5);
			Terminals.Add(new NodeTerminal(Direction.Input, X3SequenceWireDataType.DataType, "Input", "Input", geometry));
			break;
		}
		}
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitSequenceNode(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	public void UpdateDimensions(Point dimensions)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (Direction == Direction.Input)
		{
			Left -= dimensions.X - Width;
		}
		Width = dimensions.X;
		Height = dimensions.Y;
		SequenceTerminal.Bounds = new Rect(0.0, 0.0, Width, Height);
		SequenceTerminal.RelativeHotspotY = 0.5;
		SequenceTerminal.RelativeHotspotX = ((Direction != Direction.Input) ? 1 : 0);
	}
}

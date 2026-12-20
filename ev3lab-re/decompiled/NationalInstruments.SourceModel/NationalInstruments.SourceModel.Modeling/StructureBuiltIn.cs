using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "TODO")]
public class StructureBuiltIn : Node, IStructureBuiltIn
{
	private StructureBuiltInHelper _structureBuiltInHelper;

	public Structure Structure => StructureBuiltInHelper.Structure;

	public NestedDiagram NestedDiagram => StructureBuiltInHelper.NestedDiagram;

	public override bool CanDelete => StructureBuiltInHelper.CanDelete;

	public override bool Reparentable => StructureBuiltInHelper.Reparentable;

	public StructureBuiltInHelper StructureBuiltInHelper => _structureBuiltInHelper;

	public bool DoHandleViewElement => false;

	public bool DoHandleOverlappingStructures => false;

	public bool DoVerticalAdjustmentForStructureResize => false;

	public bool DoHorizontalAdjustmentForStructureResize => false;

	public bool DoHandleNestedDiagramBoundsChangeVertical => false;

	public bool DoHandleNestedDiagramBoundsChangeHorizontal => false;

	public StructureBuiltIn()
	{
		_structureBuiltInHelper = new StructureBuiltInHelper(this);
	}

	public override void EnsureView()
	{
		base.EnsureView();
		StructureBuiltInHelper.EnsureView();
	}
}

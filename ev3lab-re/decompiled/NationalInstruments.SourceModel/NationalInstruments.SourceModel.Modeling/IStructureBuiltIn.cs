namespace NationalInstruments.SourceModel.Modeling;

public interface IStructureBuiltIn
{
	StructureBuiltInHelper StructureBuiltInHelper { get; }

	bool DoHandleViewElement { get; }

	bool DoHandleOverlappingStructures { get; }

	bool DoVerticalAdjustmentForStructureResize { get; }

	bool DoHorizontalAdjustmentForStructureResize { get; }

	bool DoHandleNestedDiagramBoundsChangeVertical { get; }

	bool DoHandleNestedDiagramBoundsChangeHorizontal { get; }
}

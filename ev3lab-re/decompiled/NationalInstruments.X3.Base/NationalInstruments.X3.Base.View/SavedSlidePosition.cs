namespace NationalInstruments.X3.Base.View;

public class SavedSlidePosition
{
	public int? ParentIndex { get; set; }

	public int Index { get; set; }

	public int? BuildingInstructionIndex { get; set; }

	public SavedSlidePosition(int? parentIndex, int index, int? buildingInstructionIndex)
	{
		ParentIndex = parentIndex;
		Index = index;
		BuildingInstructionIndex = buildingInstructionIndex;
	}
}

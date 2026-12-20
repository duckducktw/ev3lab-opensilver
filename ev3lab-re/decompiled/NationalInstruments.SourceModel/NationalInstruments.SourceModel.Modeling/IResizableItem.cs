namespace NationalInstruments.SourceModel.Modeling;

public interface IResizableItem
{
	PlacementResizeImportance PlacementResizeImportance { get; }

	PlacementPosition PlacementPosition { get; }

	ResizeDirection ResizeDirections { get; }

	double MinWidth { get; }

	double MinHeight { get; }
}

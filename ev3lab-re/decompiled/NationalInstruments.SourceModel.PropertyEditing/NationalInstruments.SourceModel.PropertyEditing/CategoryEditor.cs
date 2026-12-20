using System.Windows;

namespace NationalInstruments.SourceModel.PropertyEditing;

public abstract class CategoryEditor
{
	public abstract DataTemplate EditorTemplate { get; }

	public abstract string TargetCategory { get; }

	public abstract bool ConsumesProperty(PropertyEntry entry);
}

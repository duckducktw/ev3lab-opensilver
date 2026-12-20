using System.Windows;

namespace NationalInstruments.SourceModel.PropertyEditing;

public class ExtendedPropertyValueEditor : PropertyValueEditor
{
	public DataTemplate ExtendedEditorTemplate { get; set; }

	public ExtendedPropertyValueEditor(DataTemplate inlineEditorTemplate, DataTemplate extendedEditorTemplate)
		: base(inlineEditorTemplate)
	{
		ExtendedEditorTemplate = extendedEditorTemplate;
	}

	public ExtendedPropertyValueEditor()
		: this(null, null)
	{
	}
}

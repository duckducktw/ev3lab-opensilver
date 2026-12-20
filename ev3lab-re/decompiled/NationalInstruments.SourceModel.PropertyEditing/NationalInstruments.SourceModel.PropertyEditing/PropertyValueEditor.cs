using System.Windows;

namespace NationalInstruments.SourceModel.PropertyEditing;

public class PropertyValueEditor
{
	public DataTemplate InlineEditorTemplate { get; set; }

	public PropertyValueEditor(DataTemplate inlineEditorTemplate)
	{
		InlineEditorTemplate = inlineEditorTemplate;
	}

	public PropertyValueEditor()
		: this(null)
	{
	}
}

using System.ComponentModel.Composition;
using System.Windows;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

[TargetCategory("Events")]
[Export(typeof(CategoryEditor))]
public class EventsCategoryEditor : CategoryEditor
{
	private EventsCategoryEditorResources _resources = new EventsCategoryEditorResources();

	public override DataTemplate EditorTemplate
	{
		get
		{
			object obj = ((ResourceDictionary)_resources)[(object)"EditorTemplate"];
			return (DataTemplate)((obj is DataTemplate) ? obj : null);
		}
	}

	public override string TargetCategory => "Events";

	public override bool ConsumesProperty(PropertyEntry entry)
	{
		return entry.PropertyName == "EventProperties.Events";
	}
}

using System.ComponentModel.Composition;
using System.Windows;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

[Export(typeof(CategoryEditor))]
[TargetCategory("Animations")]
public class AnimationsCategoryEditor : CategoryEditor
{
	private AnimationCategoryEditorResources _resources = new AnimationCategoryEditorResources();

	public override DataTemplate EditorTemplate
	{
		get
		{
			object obj = ((ResourceDictionary)_resources)[(object)"EditorTemplate"];
			return (DataTemplate)((obj is DataTemplate) ? obj : null);
		}
	}

	public override string TargetCategory => "Animations";

	public override bool ConsumesProperty(PropertyEntry entry)
	{
		return entry.PropertyName == "AnimationProperties.Animations";
	}
}

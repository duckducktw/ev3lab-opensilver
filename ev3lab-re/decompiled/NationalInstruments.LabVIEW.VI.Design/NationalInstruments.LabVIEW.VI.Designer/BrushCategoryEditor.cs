using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

[TargetCategory("Appearance")]
[Export(typeof(CategoryEditor))]
public class BrushCategoryEditor : CategoryEditor
{
	private BrushCategoryEditorResources _resources = new BrushCategoryEditorResources();

	public override DataTemplate EditorTemplate
	{
		get
		{
			object obj = ((ResourceDictionary)_resources)[(object)"EditorTemplate"];
			return (DataTemplate)((obj is DataTemplate) ? obj : null);
		}
	}

	public override string TargetCategory => "Appearance";

	public override bool ConsumesProperty(PropertyEntry entry)
	{
		return IsPropertySupported(entry);
	}

	public static bool IsPropertySupported(PropertyEntry entry)
	{
		return (object)entry.PropertyType == typeof(Brush);
	}
}

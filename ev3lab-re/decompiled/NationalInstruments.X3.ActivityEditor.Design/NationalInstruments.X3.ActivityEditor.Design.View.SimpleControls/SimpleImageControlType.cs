using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[Export(typeof(ISimpleControlType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "Image")]
[Export(typeof(ISimpleControlButtonSelectorsType))]
public sealed class SimpleImageControlType : SimpleControlType<SimpleImageControl>, ISimpleControlButtonSelectorsType
{
	public SimpleImageControlType()
	{
		Name = NationalInstruments.X3.Localization.ActivityEditor.SimpleControlNameImage;
		ContextHelpKey = "ContentEditorSlideTypePickerImage";
		SelectorImagePath = "Resources/simple-control-image.png";
		Weight = 1.0;
	}
}

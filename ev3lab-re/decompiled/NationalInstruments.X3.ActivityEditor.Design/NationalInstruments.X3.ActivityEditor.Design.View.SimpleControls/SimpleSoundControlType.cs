using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[ExportMetadata("UniqueID", "Sound")]
[Export(typeof(ISimpleControlButtonSelectorsType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ISimpleControlType))]
public sealed class SimpleSoundControlType : SimpleControlType<SimpleSoundControl>, ISimpleControlButtonSelectorsType
{
	public SimpleSoundControlType()
	{
		Name = NationalInstruments.X3.Localization.ActivityEditor.SimpleControlNameSound;
		ContextHelpKey = "ContentEditorSlideTypePickerSound";
		SelectorImagePath = "Resources/simple-control-sound.png";
		Weight = 4.0;
	}
}

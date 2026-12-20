using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[Export(typeof(ISimpleControlButtonSelectorsType))]
[Export(typeof(ISimpleControlType))]
[ExportMetadata("UniqueID", "Video")]
[PartCreationPolicy(CreationPolicy.Shared)]
public sealed class SimpleVideoControlType : SimpleControlType<SimpleVideoControl>, ISimpleControlButtonSelectorsType
{
	public SimpleVideoControlType()
	{
		Name = NationalInstruments.X3.Localization.ActivityEditor.SimpleControlNameVideo;
		ContextHelpKey = "ContentEditorSlideTypePickerVideo";
		SelectorImagePath = "Resources/simple-control-video.png";
		Weight = 3.0;
	}
}

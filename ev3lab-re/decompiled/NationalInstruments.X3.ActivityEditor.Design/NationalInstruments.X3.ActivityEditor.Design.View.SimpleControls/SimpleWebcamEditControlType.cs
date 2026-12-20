using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[ExportMetadata("UniqueID", "Webcam")]
[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ISimpleControlButtonSelectorsType))]
[Export(typeof(ISimpleControlType))]
public sealed class SimpleWebcamEditControlType : SimpleControlType<SimpleWebcamControl>, ISimpleControlButtonSelectorsType
{
	public SimpleWebcamEditControlType()
	{
		Name = NationalInstruments.X3.Localization.ActivityEditor.SimpleControlNameWebcam;
		ContextHelpKey = "ContentEditorSlideTypePickerWebcam";
		SelectorImagePath = "Resources/simple-control-webcam.png";
		Weight = 6.0;
	}
}

using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[Export(typeof(ISimpleControlType))]
[ExportMetadata("UniqueID", "Media")]
[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ISimpleControlButtonSelectorsType))]
public sealed class SimpleMediaControlType : SimpleControlType<SimpleMediaControl>, ISimpleControlButtonSelectorsType
{
	public SimpleMediaControlType()
	{
		Name = NationalInstruments.X3.Localization.ActivityEditor.SimpleControlNameMedia;
		ContextHelpKey = "ContentEditorSlideTypePickerDocument";
		SelectorImagePath = "Resources/simple-control-media.png";
		Weight = 5.0;
	}
}

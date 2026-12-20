using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[Export(typeof(ISimpleControlType))]
[Export(typeof(ISimpleControlButtonSelectorsType))]
[PartCreationPolicy(CreationPolicy.Shared)]
[ExportMetadata("UniqueID", "BuildInstructions")]
public sealed class SimpleBuildInstructionsControlType : SimpleControlType<SimpleBuildInstructionsControl>, ISimpleControlButtonSelectorsType
{
	public SimpleBuildInstructionsControlType()
	{
		Name = NationalInstruments.X3.Localization.ActivityEditor.SimpleControlNameBuildInstructions;
		ContextHelpKey = "ContentEditorSlideTypePickerBuildingInstruction";
		SelectorImagePath = "Resources/simple-control-build-instructions.png";
		Weight = 2.0;
	}
}

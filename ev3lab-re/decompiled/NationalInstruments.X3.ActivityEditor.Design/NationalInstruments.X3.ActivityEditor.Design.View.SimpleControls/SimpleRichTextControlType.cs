using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ISimpleControlButtonSelectorsType))]
[Export(typeof(ISimpleControlType))]
[ExportMetadata("UniqueID", "RichText")]
public sealed class SimpleRichTextControlType : SimpleControlType<SimpleRichTextControl>, IProvideInitObject, ISimpleControlButtonSelectorsType
{
	public object InitObject => 0;

	public SimpleRichTextControlType()
	{
		Name = NationalInstruments.X3.Localization.ActivityEditor.SimpleControlNameRichText;
		ContextHelpKey = "ContentEditorSlideTypePickerText";
		SelectorImagePath = "Resources/simple-control-text.png";
		Weight = 0.0;
	}
}

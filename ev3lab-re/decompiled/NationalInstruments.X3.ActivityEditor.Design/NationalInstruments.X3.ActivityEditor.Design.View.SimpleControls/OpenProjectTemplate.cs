using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[Export(typeof(IRichTextButton))]
[Export(typeof(IOnSlideChange))]
public class OpenProjectTemplate : JavaScriptCommand, IRichTextButton, IOnSlideChange
{
	public OpenProjectTemplate()
		: base(NationalInstruments.X3.Localization.ActivityEditor.ActionOpenProjectTemplate, NationalInstruments.X3.Localization.ActivityEditor.ActionOpenProjectTemplateButtonText, "OpenProjectTemplate", new List<string> { string.Format(NationalInstruments.X3.Localization.ActivityEditor.ActionOpenProjectTemplateArgument1, ".ev3") }, "ContentEditorActionPickerOpenProjectTemplate", new List<string> { NationalInstruments.X3.Localization.ActivityEditor.ActionOpenProjectTemplateWatermark })
	{
	}
}

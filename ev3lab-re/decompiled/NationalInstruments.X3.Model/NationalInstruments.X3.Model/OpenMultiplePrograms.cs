using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.Model;

[Export(typeof(IRichTextButton))]
[Export(typeof(IOnSlideChange))]
public class OpenMultiplePrograms : JavaScriptCommand, IRichTextButton, IOnSlideChange
{
	public OpenMultiplePrograms()
		: base(NationalInstruments.X3.Localization.Model.ActionOpenMultiplePrograms, NationalInstruments.X3.Localization.Model.ActionOpenMultipleProgramsDefaultButton, "OpenPrograms", new List<string> { NationalInstruments.X3.Localization.Model.ActionOpenMultipleProgramsArgument1 }, "ContentEditorActionPickerOpenMultiplePrograms", new List<string> { ActivityEditor.ActionOpenMultipleProgramsWatermark })
	{
	}
}

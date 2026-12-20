using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[Export(typeof(IRichTextButton))]
public class GoToNextButton : JavaScriptCommand, IRichTextButton
{
	public GoToNextButton()
		: base(NationalInstruments.X3.Localization.ActivityEditor.ActionGoToNextPage, NationalInstruments.X3.Localization.ActivityEditor.ActionGoToNextPageButtonText, "NavigateActivity-GoToNextSlide", null, "ContentEditorActionPickerGoToNextSlide", null)
	{
	}
}

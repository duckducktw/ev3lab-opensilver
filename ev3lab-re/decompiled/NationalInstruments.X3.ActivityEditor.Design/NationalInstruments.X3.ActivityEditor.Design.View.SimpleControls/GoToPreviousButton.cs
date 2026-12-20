using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[Export(typeof(IRichTextButton))]
public class GoToPreviousButton : JavaScriptCommand, IRichTextButton
{
	public GoToPreviousButton()
		: base(NationalInstruments.X3.Localization.ActivityEditor.ActionGoToPreviousPage, NationalInstruments.X3.Localization.ActivityEditor.ActionGoToPreviousPageButtonText, "NavigateActivity-GoToPreviousSlide", null, "ContentEditorActionPickerGoToPreviousSlide", null)
	{
	}
}

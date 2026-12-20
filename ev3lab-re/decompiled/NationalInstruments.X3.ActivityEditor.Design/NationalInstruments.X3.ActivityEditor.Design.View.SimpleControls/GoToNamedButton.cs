using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

[Export(typeof(IRichTextButton))]
public class GoToNamedButton : JavaScriptCommand, IRichTextButton, IArgumentChoices
{
	[Import]
	public IDocumentManager DocumentManager { get; set; }

	public ReadOnlyCollection<ArgumentChoice> ArgumentChoices
	{
		get
		{
			GuidedHelpViewModel guidedHelpViewModel = GuidedHelpHelper.GetGuidedHelpViewModel(DocumentManager);
			List<string> slideNames = guidedHelpViewModel.GetSlideNames();
			if (slideNames != null)
			{
				List<ArgumentChoice> list = slideNames.Select((string t) => new ArgumentChoice
				{
					Key = t,
					DisplayValue = t
				}).ToList();
				return new ReadOnlyCollection<ArgumentChoice>(list);
			}
			return null;
		}
	}

	public GoToNamedButton()
		: base(NationalInstruments.X3.Localization.ActivityEditor.ActionGoToNamedPage, NationalInstruments.X3.Localization.ActivityEditor.ActionGoToNamedPageButtonText, "NavigateActivity-GoToNamedSlide", new List<string> { NationalInstruments.X3.Localization.ActivityEditor.ActionGoToNamedPageArgument1 }, "ContentEditorActionPickerGoToNamedSlide", null)
	{
	}
}

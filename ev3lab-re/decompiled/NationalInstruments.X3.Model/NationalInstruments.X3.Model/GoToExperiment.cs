using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.Model;

[Export(typeof(IRichTextButton))]
[Export(typeof(IOnSlideChange))]
public class GoToExperiment : JavaScriptCommand, IRichTextButton, IOnSlideChange, IArgumentChoices
{
	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public UserVisibleHelper UserVisibleHelper { get; set; }

	public ReadOnlyCollection<ArgumentChoice> ArgumentChoices
	{
		get
		{
			Collection<ArgumentChoice> collection = new Collection<ArgumentChoice>();
			IEnumerable<SourceFileReference> enumerable = from t in UserVisibleHelper.GetSourceFileReferencesToShow(showHiddenStuff: false)
				where t.Name.ToString().EndsWith(".ev3e")
				select t;
			foreach (SourceFileReference item2 in enumerable)
			{
				ArgumentChoice argumentChoice = new ArgumentChoice();
				argumentChoice.Key = item2.Name.ToString();
				argumentChoice.DisplayValue = item2.Name.ToString();
				ArgumentChoice item = argumentChoice;
				collection.Add(item);
			}
			return new ReadOnlyCollection<ArgumentChoice>(collection);
		}
	}

	public GoToExperiment()
		: base(NationalInstruments.X3.Localization.Model.ActionGoToExperiment, NationalInstruments.X3.Localization.Model.ActionGoToExperimentDefaultButton, "GoToExperiment", new List<string> { NationalInstruments.X3.Localization.Model.ActionGoToExperimentArgument1 }, "ContentEditorActionPickerGoToExperiment", null)
	{
	}
}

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
public class GoToProgram : JavaScriptCommand, IRichTextButton, IOnSlideChange, IArgumentChoices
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
				where t.Name.ToString().EndsWith(".ev3p")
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

	public GoToProgram()
		: base(NationalInstruments.X3.Localization.Model.ActionGoToProgram, NationalInstruments.X3.Localization.Model.ActionGoToProgramDefaultButton, "GoToProgram", new List<string> { NationalInstruments.X3.Localization.Model.ActionGoToProgramArgument1 }, "ContentEditorActionPickerGoToProgram", null)
	{
	}
}

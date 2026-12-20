using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.Model;

[Export(typeof(IRichTextButton))]
[Export(typeof(IOnSlideChange))]
public class OpenWebsite : JavaScriptCommand, IRichTextButton, IOnSlideChange
{
	public OpenWebsite()
		: base(NationalInstruments.X3.Localization.Model.ActionOpenWebsite, NationalInstruments.X3.Localization.Model.ActionOpenWebsiteDefaultButton, "OpenWebsite", new List<string> { NationalInstruments.X3.Localization.Model.ActionOpenWebsiteArgument1 }, "ContentEditorActionPickerOpenWebsite", new List<string> { "www.LEGO.com" })
	{
	}
}

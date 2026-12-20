using System.Collections.Generic;
using System.ComponentModel.Composition;

namespace NationalInstruments.X3.Base;

[PartMetadata("ForRootCatalog", null)]
[Export(typeof(AdobeAnalyticsLogger))]
public class AdobeAnalyticsLogger
{
	public static readonly string ConnectionActionId = "action.custom.connection";

	public static readonly string LobbyStateId = "Lobby";

	public static readonly string ProjectActionId = "action.custom.Project";

	public static readonly string LanguageSelectorActionId = "action.custom.language";

	public static readonly string HelpActionId = "action.custom.help";

	public static readonly string EditorStateId = "canvas";

	public static readonly string EditorBlockActionId = "action.code.block";

	public static readonly string EditorProgramActionId = "action.code.execution";

	public static readonly string MyBlockEditorStateId = "MyBlock";

	public static readonly string FirmwareUpdateStateId = "FirmwareUpdate";

	public static readonly string ImageEditorStateId = "ImageEditor";

	public static readonly string SoundEditorStateId = "SoundEditor";

	public static readonly string DataloggingStateId = "Datalogging";

	private string eduDevAccount = "legoapp.ev3.education.dev";

	private string retailDevAccount = "legoapp.ev3.retail.dev";

	private string eduAccount = "legoapp.ev3.education";

	private string retailAccount = "legoapp.ev3.retail";

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public void Track(string pageName, object rootLayoutObject)
	{
	}

	public void Track(string pageName, object rootLayoutObject, Dictionary<string, object> trackData)
	{
	}
}

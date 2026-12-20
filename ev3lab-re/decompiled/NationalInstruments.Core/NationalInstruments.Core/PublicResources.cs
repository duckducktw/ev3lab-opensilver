using NationalInstruments.Core.Resources;

namespace NationalInstruments.Core;

public static class PublicResources
{
	public static string NationalInstruments => LanguageInvariantResources.NationalInstruments;

	public static string MissingStringResource => LocalizerExtension.MissingString;

	public static string DialogAbort => CommonDialogStrings.Abort;

	public static string DialogCancel => CommonDialogStrings.Cancel;

	public static string DialogContinue => CommonDialogStrings.Continue;

	public static string DialogOK => CommonDialogStrings.OK;

	public static string DialogSave => CommonDialogStrings.Save;
}

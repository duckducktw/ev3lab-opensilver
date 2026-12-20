namespace NationalInstruments.X3.LauncherShared;

public class FindFontAndPushIntoDllRequest : LauncherRequest
{
	public string PostscriptName { get; set; }

	public string FamilyName { get; set; }
}

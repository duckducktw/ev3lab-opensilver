namespace NationalInstruments.X3.LauncherShared;

public abstract class FontPushedIntoDllResponse : LauncherResponse
{
	public string DllPath { get; set; }

	public string FallbackString { get; set; }
}

namespace NationalInstruments.X3.ClientInterfaces;

public class AppShutdownRequest : ClientRequest
{
	public bool KillApp { get; set; }

	public bool CrashAppUIThread { get; set; }

	public bool CrashAppOtherThread { get; set; }

	public string CrashAppExceptionString { get; set; }
}
